window.localStorageDb = {
    getAll: function (key) {
        var data = localStorage.getItem(key);
        return data ? JSON.parse(data) : [];
    },
    saveAll: function (key, items) {
        localStorage.setItem(key, JSON.stringify(items));
    }
};
