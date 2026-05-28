using System.Net;
using System.Net.Http.Json;
using DynamicPortal.TEST.Contracts;

namespace DynamicPortal.TEST.Services;

public class BaseApiService<T>
{
    private readonly HttpClient _httpClient;
    private readonly string _endpoint;

    public BaseApiService(HttpClient httpClient)
    {
        _httpClient = httpClient;
        _endpoint = typeof(T).Name;
    }

    public virtual async Task<ApiResult<PagedResult<T>>> GetPagedAsync(PagedRequest request, CancellationToken cancellationToken = default)
    {
        var query = new Dictionary<string, string?>
        {
            ["pageIndex"] = request.PageIndex.ToString(),
            ["pageSize"] = request.PageSize.ToString(),
            ["search"] = request.Search,
            ["sortBy"] = request.SortBy,
            ["sortDescending"] = request.SortDescending.ToString()
        };

        foreach (var filter in request.Filters)
        {
            query[$"filter_{filter.Key}"] = filter.Value;
        }

        var queryString = string.Join("&", query
            .Where(x => !string.IsNullOrWhiteSpace(x.Value))
            .Select(x => $"{Uri.EscapeDataString(x.Key)}={Uri.EscapeDataString(x.Value!)}"));

        return await SendAsync<PagedResult<T>>(HttpMethod.Get, $"{_endpoint}?{queryString}", null, cancellationToken);
    }

    public virtual Task<ApiResult<T>> GetByIdAsync(string id, CancellationToken cancellationToken = default)
    {
        return SendAsync<T>(HttpMethod.Get, $"{_endpoint}/{Uri.EscapeDataString(id)}", null, cancellationToken);
    }

    public virtual Task<ApiResult<T>> CreateAsync<TRequest>(TRequest request, CancellationToken cancellationToken = default)
    {
        return SendAsync<T>(HttpMethod.Post, _endpoint, request, cancellationToken);
    }

    public virtual Task<ApiResult<T>> UpdateAsync<TRequest>(string id, TRequest request, CancellationToken cancellationToken = default)
    {
        return SendAsync<T>(HttpMethod.Put, $"{_endpoint}/{Uri.EscapeDataString(id)}", request, cancellationToken);
    }

    public virtual Task<ApiResult<bool>> DeleteAsync(string id, CancellationToken cancellationToken = default)
    {
        return SendAsync<bool>(HttpMethod.Delete, $"{_endpoint}/{Uri.EscapeDataString(id)}", null, cancellationToken);
    }

    protected async Task<ApiResult<TResult>> SendAsync<TResult>(HttpMethod method, string url, object? body, CancellationToken cancellationToken)
    {
        using var message = new HttpRequestMessage(method, url);
        if (body is not null)
        {
            message.Content = JsonContent.Create(body);
        }

        try
        {
            using var response = await _httpClient.SendAsync(message, cancellationToken);
            if (response.IsSuccessStatusCode)
            {
                var data = await response.Content.ReadFromJsonAsync<TResult>(cancellationToken: cancellationToken);
                return ApiResult<TResult>.Ok(data);
            }

            var error = await MapErrorAsync(response, cancellationToken);
            return ApiResult<TResult>.Fail(error.Message, error);
        }
        catch (OperationCanceledException)
        {
            throw;
        }
        catch (Exception ex)
        {
            return ApiResult<TResult>.Fail("Không thể kết nối dịch vụ.", new ApiError
            {
                Code = "CLIENT_ERROR",
                Message = ex.Message
            });
        }
    }

    private static async Task<ApiError> MapErrorAsync(HttpResponseMessage response, CancellationToken cancellationToken)
    {
        var message = response.StatusCode switch
        {
            HttpStatusCode.Unauthorized => "Phiên đăng nhập đã hết hạn.",
            HttpStatusCode.Forbidden => "Bạn không có quyền thực hiện thao tác này.",
            HttpStatusCode.NotFound => "Không tìm thấy dữ liệu.",
            HttpStatusCode.InternalServerError => "Lỗi hệ thống. Vui lòng thử lại sau.",
            _ => "Yêu cầu không thành công."
        };

        var detail = await response.Content.ReadAsStringAsync(cancellationToken);
        return new ApiError
        {
            Code = ((int)response.StatusCode).ToString(),
            Message = string.IsNullOrWhiteSpace(detail) ? message : detail
        };
    }
}
