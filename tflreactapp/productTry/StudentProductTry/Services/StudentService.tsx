const API_URL = "http://localhost:5122/api/students";

export interface Student {
  studentName: string;
  age: number;
  course: string;
  city: string;
}

export const addStudent = async (student: Student) => {
  const response = await fetch(API_URL, {
    method: "POST",
    headers: {
      "Content-Type": "application/json"
    },
    body: JSON.stringify(student)
  });

  if (!response.ok) {
    throw new Error("Student registration failed");
  }

  return await response.json();
};