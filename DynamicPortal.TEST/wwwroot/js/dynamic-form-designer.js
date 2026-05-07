// dynamic-form-designer.js
// Quản lý GridStack cho trang Form Designer
window.dynamicFormDesigner = {
    escapeHtml: function (value) {
        if (value === null || value === undefined) return '';
        return String(value)
            .replace(/&/g, '&amp;')
            .replace(/</g, '&lt;')
            .replace(/>/g, '&gt;')
            .replace(/"/g, '&quot;')
            .replace(/'/g, '&#39;');
    },
    getTypeDisplayName: function (fieldType) {
        var type = (fieldType || '').toString().toLowerCase();
        switch (type) {
            case 'textbox': return 'textbox';
            case 'textarea': return 'text area';
            case 'number': return 'number';
            case 'datetime': return 'datetime';
            case 'combobox': return 'combobox';
            case 'checkbox': return 'checkbox';
            case 'file_upload': return 'file upload';
            case 'child_table': return 'child table';
            default: return (fieldType || '').toString().toUpperCase();
        }
    },
    buildWidgetMarkup: function (label, fieldId, typeDisplay, fieldType) {
        var safeLabel = this.escapeHtml(label || fieldId || '');
        var resolvedTypeDisplay = typeDisplay || this.getTypeDisplayName(fieldType);
        var safeTypeDisplay = this.escapeHtml(resolvedTypeDisplay || fieldType || '');
        var safeType = this.escapeHtml((fieldType || '').toString().toUpperCase());
        var typeText = safeTypeDisplay || safeType;
        return '<div class="form-designer-widget">'
            + '<div class="field-label">' + safeLabel + '</div>'
            + '<div class="field-type">' + typeText + '</div>'
            + '</div>';
    },
    grid: null,
    isLoadingLayout: false,     // Cờ tránh vòng lặp khi C# load lại layout
    pendingFieldMap: [],        // Hàng chờ: Mỗi phần tử = {el: HTMLElement, fieldId: string}

    init: function (containerId, dotNetHelper) {
        if (typeof GridStack === 'undefined') {
            console.error('GridStack is not loaded');
            return;
        }

        // Cấu hình kéo từ Toolbox vào Grid
        GridStack.setupDragIn('.newWidget', {
            appendTo: 'body',
            helper: 'clone'
        });

        var options = {
            column: 12,
            acceptWidgets: true,         // Chấp nhận kéo widget từ ngoài vào
            removable: '#trash',         // Cho phép xóa bằng cách kéo vào #trash
            cellHeight: 60,
            margin: 6
        };

        this.grid = GridStack.init(options, '#' + containerId);
        var self = window.dynamicFormDesigner;

        // ============================
        // SỰ KIỆN: Thêm item mới (kéo từ Toolbox)
        // Sử dụng dataType từ thuộc tính gốc, gọi C# tạo field,
        // sau đó dùng MutationObserver để tìm đúng phần tử DOM mới
        // ============================
        this.grid.on('added', function (event, items) {
            if (self.isLoadingLayout) return;

            var layoutData = items.map(function (item) {
                // Lấy data-type từ thuộc tính gốc hoặc el hiện tại
                var widgetType = item.el.getAttribute('data-type') || 'textbox';
                return {
                    type: widgetType,
                    x: item.x,
                    y: item.y,
                    w: item.w,
                    h: item.h
                };
            });

            dotNetHelper.invokeMethodAsync('OnItemsAdded', layoutData).then(function (fields) {
                if (!fields || fields.length === 0) return;

                // Tìm các phần tử trong grid CHƯA có data-field-id (là phần tử mới vừa thêm)
                var gridEl = document.getElementById(containerId);
                var allItems = gridEl ? Array.from(gridEl.children) : [];
                var newDomItems = allItems.filter(function (el) {
                    return !el.getAttribute('data-field-id');
                });

                // Gán field-id và cập nhật nội dung hiển thị
                fields.forEach(function (field, index) {
                    var domEl = items[index] && items[index].el ? items[index].el : null;
                    if (domEl) {
                        var fieldType = field.type || field.Type || 'textbox';
                        var fieldTypeDisplay = field.typeDisplay || field.TypeDisplay || fieldType;
                        domEl.setAttribute('data-field-id', field.id);
                        domEl.setAttribute('data-field-type', fieldType);
                        domEl.setAttribute('data-field-type-display', fieldTypeDisplay);
                        var contentDiv = domEl.querySelector('.grid-stack-item-content');
                        if (contentDiv) {
                            contentDiv.innerHTML = self.buildWidgetMarkup(field.label || field.id, field.id, fieldTypeDisplay, fieldType);
                        }
                    }
                });
            });
        });

        // ============================
        // SỰ KIỆN: Di chuyển / Resize item
        // ============================
        this.grid.on('change', function (event, items) {
            if (self.isLoadingLayout) return;
            var gridEl = document.getElementById(containerId);

            var layoutData = items.map(function (item) {
                // Tìm lại DOM element bằng cách duyệt tất cả item trong grid
                // Vì item.el có thể không có data-field-id, tìm theo vị trí
                var allItems = gridEl ? Array.from(gridEl.children) : [];
                var domEl = allItems.find(function (el) {
                    var gsX = parseInt(el.getAttribute('gs-x') || -1);
                    var gsY = parseInt(el.getAttribute('gs-y') || -1);
                    return gsX === item.x && gsY === item.y;
                }) || item.el;

                return {
                    id: domEl ? (domEl.getAttribute('data-field-id') || '') : '',
                    x: item.x,
                    y: item.y,
                    w: item.w,
                    h: item.h
                };
            });
            dotNetHelper.invokeMethodAsync('OnLayoutChanged', layoutData);
        });

        this.grid.on('removed', function (event, items) {
            if (self.isLoadingLayout) return;
            var removedIds = (items || [])
                .map(function (item) {
                    return item && item.el ? (item.el.getAttribute('data-field-id') || '') : '';
                })
                .filter(function (id) { return !!id; });

            if (removedIds.length > 0) {
                dotNetHelper.invokeMethodAsync('OnItemsRemoved', removedIds);
            }
        });

        // ============================
        // SỰ KIỆN: Click để chọn item (hiện Properties Panel)
        // Dùng event delegation - bắt trên container để áp dụng cả item mới
        // ============================
        var gridElement = document.getElementById(containerId);
        gridElement.addEventListener('click', function (e) {
            var itemEl = e.target.closest('[data-field-id]');
            if (itemEl && gridElement.contains(itemEl)) {
                var fieldId = itemEl.getAttribute('data-field-id');
                if (fieldId) {
                    dotNetHelper.invokeMethodAsync('OnItemSelected', fieldId);
                    return;
                }
            }
        });
    },

    // Tải lại toàn bộ layout từ C# (khi load form có sẵn)
    loadLayout: function (containerId, layoutItems) {
        if (!this.grid) return;

        window.dynamicFormDesigner.isLoadingLayout = true;
        this.grid.removeAll();

        layoutItems.forEach(function (item) {
            // GridStack tự tạo .grid-stack-item-content wrapper, chỉ truyền nội dung widget để tránh nested wrapper làm lệch chiều cao/style
            var fieldType = item.type || 'textbox';
            var fieldTypeDisplay = item.typeDisplay || fieldType;
            var widgetContent = this.buildWidgetMarkup(item.label || item.id, item.id, fieldTypeDisplay, fieldType);
            var widget = this.grid.addWidget({
                x: item.x,
                y: item.y,
                w: item.w,
                h: item.h,
                content: widgetContent
            });
            if (widget) {
                widget.setAttribute('data-field-id', item.id);
                widget.setAttribute('data-field-type', fieldType);
                widget.setAttribute('data-field-type-display', fieldTypeDisplay);
            }
        }.bind(this));

        window.dynamicFormDesigner.isLoadingLayout = false;
    },

    // Cập nhật Label của 1 item trong Grid DOM (khi user đổi tên ở Properties Panel)
    updateFieldLabel: function (fieldId, newLabel, fieldTypeDisplay) {
        var gridEl = document.getElementById('grid-container');
        if (!gridEl) return;
        var itemEl = Array.from(gridEl.querySelectorAll('[data-field-id]')).find(function (el) {
            return el.getAttribute('data-field-id') === fieldId;
        });
        if (itemEl) {
            var widgetDiv = itemEl.querySelector('.form-designer-widget');
            if (widgetDiv) {
                var fieldType = itemEl.getAttribute('data-field-type') || 'textbox';
                var resolvedTypeDisplay = fieldTypeDisplay || itemEl.getAttribute('data-field-type-display') || fieldType;
                itemEl.setAttribute('data-field-type-display', resolvedTypeDisplay);
                widgetDiv.innerHTML = '<div class="field-label">' + this.escapeHtml(newLabel) + '</div>'
                    + '<div class="field-type">' + this.escapeHtml(resolvedTypeDisplay) + '</div>';
            }
        }
    },

    // Lấy layout hiện tại (dùng cho debug)
    updateFieldId: function (oldFieldId, newFieldId) {
        var gridEl = document.getElementById('grid-container');
        if (!gridEl) return;
        var itemEl = Array.from(gridEl.querySelectorAll('[data-field-id]')).find(function (el) {
            return el.getAttribute('data-field-id') === oldFieldId;
        });
        if (itemEl) {
            itemEl.setAttribute('data-field-id', newFieldId);
        }
    },

    getLayout: function () {
        if (!this.grid) return [];
        return this.grid.save();
    },

    initPreview: function (containerId) {
        if (typeof GridStack === 'undefined') return;
        
        var options = {
            column: 12,
            staticGrid: true, // Vô hiệu hóa kéo thả/resize hoàn toàn
            cellHeight: 60,
            margin: 6
        };
        
        GridStack.init(options, '#' + containerId);
    },

    initStaticGrid: function (selector) {
        if (typeof GridStack === 'undefined') return;
        var options = {
            staticGrid: true,
            margin: 0,
            cellHeight: 'auto'
        };
        GridStack.init(options, selector);
    }
};
