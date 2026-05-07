using System.Text.Json;
using DynamicPortal.TEST.Models;
using Microsoft.JSInterop;

namespace DynamicPortal.TEST.Services;

public interface IFakeFormService
{
    Task<List<FakeFormTemplate>> GetAllAsync();
    Task<FakeFormTemplate?> GetByIdAsync(Guid id);
    Task<bool> CreateAsync(FakeFormTemplate template);
    Task<bool> UpdateAsync(FakeFormTemplate template);
    Task<bool> DeleteAsync(Guid id);
}

public class FakeFormService : IFakeFormService
{
    private readonly IJSRuntime _jsRuntime;
    private const string StorageKey = "fake_forms_db";

    public FakeFormService(IJSRuntime jsRuntime)
    {
        _jsRuntime = jsRuntime;
    }

    public async Task<List<FakeFormTemplate>> GetAllAsync()
    {
        try
        {
            var data = await _jsRuntime.InvokeAsync<List<FakeFormTemplate>>("localStorageDb.getAll", StorageKey);
            return data ?? new List<FakeFormTemplate>();
        }
        catch
        {
            return new List<FakeFormTemplate>();
        }
    }

    public async Task<FakeFormTemplate?> GetByIdAsync(Guid id)
    {
        var all = await GetAllAsync();
        return all.FirstOrDefault(x => x.Id == id);
    }

    public async Task<bool> CreateAsync(FakeFormTemplate template)
    {
        var all = await GetAllAsync();
        if(template.Id == Guid.Empty) template.Id = Guid.NewGuid();
        template.CreatedDate = DateTime.Now;
        all.Add(template);
        await _jsRuntime.InvokeVoidAsync("localStorageDb.saveAll", StorageKey, all);
        return true;
    }

    public async Task<bool> UpdateAsync(FakeFormTemplate template)
    {
        var all = await GetAllAsync();
        var index = all.FindIndex(x => x.Id == template.Id);
        if (index >= 0)
        {
            all[index] = template;
            await _jsRuntime.InvokeVoidAsync("localStorageDb.saveAll", StorageKey, all);
            return true;
        }
        return false;
    }

    public async Task<bool> DeleteAsync(Guid id)
    {
        var all = await GetAllAsync();
        var item = all.FirstOrDefault(x => x.Id == id);
        if (item != null)
        {
            all.Remove(item);
            await _jsRuntime.InvokeVoidAsync("localStorageDb.saveAll", StorageKey, all);
            return true;
        }
        return false;
    }
}
