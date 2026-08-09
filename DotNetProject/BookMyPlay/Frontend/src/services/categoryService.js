import axios from "axios";

const API = "http://13.205.249.172:8080/api/categories";

export const getAllCategories = () => {
    return axios.get(API);
};

export const createCategory = (category) => {
    return axios.post(API, category);
};
