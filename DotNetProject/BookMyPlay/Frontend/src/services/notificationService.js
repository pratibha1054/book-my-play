import axios from "axios";

const API = "http://13.205.249.172:8080/api/notifications";

export const getUserNotifications = (userId) => {
    return axios.get(`${API}/${userId}`);
};

export const getUnreadNotifications = (userId) => {
    return axios.get(`${API}/unread/${userId}`);
};

export const markAsRead = (id) => {
    return axios.put(`${API}/read/${id}`);
};

export const markAllAsRead = (userId) => {
    return axios.put(`${API}/read-all/${userId}`);
};

export const deleteNotification = (id) => {
    return axios.delete(`${API}/${id}`);
};
export const getNotifications = getUserNotifications;
