import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { map, Observable } from 'rxjs';
import { Category } from '../app/Model/category';

@Injectable({
  providedIn: 'root'
})
export class CategoryService {
  private baseUrl = 'https://localhost:7187/api/Category';

  constructor(private http: HttpClient) {}

  // 🔹 GET all categories (Authorized)
  getAll(): Observable<Category[]> {
    return this.http.get<any>(`${this.baseUrl}/GetAllCategories`).pipe(
      map(res => res?.$values ?? []) // backend se $values aa raha hai toh null check
    );
  }

  // 🔹 POST -> Insert Category
  add(category: Category): Observable<any> {
    return this.http.post(`${this.baseUrl}/InsertCategory`, category);
  }

  // 🔹 PUT -> Update Category
  update(id: number, category: Category): Observable<any> {
    return this.http.put(`${this.baseUrl}/UpdateCategory/${id}`, category);
  }

  // 🔹 DELETE -> Delete Category
  delete(id: number): Observable<any> {
    return this.http.delete(`${this.baseUrl}/DeleteCategory/${id}`);
  }
}


