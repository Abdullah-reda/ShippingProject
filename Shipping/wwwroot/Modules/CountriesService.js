const CountriesService = {
    GetAll: function (onSuccess, onError) {
        ApiClient.get('/api/Countres', onSuccess, onError, false);
    },

    GetById: function (id, onSuccess, onError) {
        ApiClient.get(`/api/Countres/${id}`, onSuccess, onError, false);
    }
};