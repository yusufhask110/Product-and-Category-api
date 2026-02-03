import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { Product } from '../app/Model/product';

@Injectable({ providedIn: 'root' })
export class ProductService {
  private baseUrl = 'https://localhost:7187/api/Category';

  constructor(private http: HttpClient) {}

   getAll(): Observable<Product[]> {
    return this.http.get<Product[]>(`${this.baseUrl}/producrGetall`);
  }

 add(product: Product) {
 console.log("Response from backend:", product);// Check karo console me data kaisa ja raha hai
  return this.http.post(`${this.baseUrl}/ProductInsert`, product);
}

  // update(id: number, product: Product) {
  //   return this.http.put(this.baseUrl, product);
  // }


     // 🔹 PUT (update) a product
updateprodct(id: number, product: Product): Observable<any> {
  return this.http.put(`${this.baseUrl}/UpdateProdu/${id}`, product);
}


 // delete product
deleteProduct(id: number): Observable<any> {
  return this.http.delete(`${this.baseUrl}/DeleteProduct/${id}`);
}


//linq by filering
   getProductsByCategoryId(categoryId: number): Observable<Product[]> {
    return this.http.get<Product[]>(`${this.baseUrl}/products/category/${categoryId}`);
  }



}
