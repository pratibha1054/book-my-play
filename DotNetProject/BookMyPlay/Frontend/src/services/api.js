import axios from "axios";

const api = axios.create({
    baseURL: "http://13.205.249.172:8080/api"
});

export default api;
