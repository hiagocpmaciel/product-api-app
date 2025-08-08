import axios from "axios";
import { Product } from "../types/Product";

const API_URL = "http://localhost:5000/produto";

export const createProduct = async (
  product: Omit<Product, "id">
): Promise<Product> => {
  try {
    const response = await axios.post<Product>(API_URL, product);
    return response.data;
  } catch (error) {
    const errorMessage =
      error instanceof Error ? error.message : "Unknown error";
    throw new Error("Error creating product: " + errorMessage);
  }
};

export const getProducts = async (): Promise<Product[]> => {
  try {
    const response = await axios.get<Product[]>(API_URL);
    return response.data;
  } catch (error) {
    const errorMessage =
      error instanceof Error ? error.message : "Unknown error";
    throw new Error("Error fetching products: " + errorMessage);
  }
};

export const deleteProduct = async (id: number): Promise<void> => {
  try {
    await axios.delete(`${API_URL}/${id}`);
  } catch (error) {
    const errorMessage =
      error instanceof Error ? error.message : "Unknown error";
    throw new Error("Error deleting product: " + errorMessage);
  }
};

export const updateProduct = async (
  id: number,
  product: Omit<Product, "id">
): Promise<Product> => {
  try {
    const response = await axios.put<Product>(`${API_URL}/${id}`, product);
    return response.data;
  } catch (error) {
    const errorMessage =
      error instanceof Error ? error.message : "Unknown error";
    throw new Error("Error updating product: " + errorMessage);
  }
};
