

const API_URL = "http://localhost:5124/products";

export async function getProducts() {

    const response = await fetch(API_URL);

    if (!response.ok) {
        throw new Error("Unable to fetch products");
    }

    return await response.json();
}