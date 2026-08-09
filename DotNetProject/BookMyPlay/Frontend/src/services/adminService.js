import axios from "axios";

const API = "http://13.205.249.172:8080/api/admin";

export const loginAdmin = (loginData) => {
    return axios.post(`${API}/login`, loginData);
};
