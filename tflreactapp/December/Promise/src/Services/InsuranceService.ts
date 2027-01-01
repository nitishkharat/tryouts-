


import { InsurancePolicy } from "../types/Insurance";

const API_URL = "http://localhost:5226/api";

export async function getPolicies(): Promise<InsurancePolicy[]> {

    const response = await fetch(`${API_URL}/InsurancePolicies`);

    if (!response.ok) {
        throw new Error("Failed to load policies");
    }

    const data: InsurancePolicy[] = await response.json();

    return data;
}

export async function getCustomers(): Promise<any[]> {

    const response = await fetch(`${API_URL}/Customers`);

    if (!response.ok) {
        throw new Error("Failed to load customers");
    }

    return await response.json();
}

export async function getClaims(): Promise<any[]> {

    const response = await fetch(`${API_URL}/Claims`);

    if (!response.ok) {
        throw new Error("Failed to load claims");
    }

    return await response.json();
}
