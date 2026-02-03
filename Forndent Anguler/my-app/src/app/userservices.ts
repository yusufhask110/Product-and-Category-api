import { Injectable } from '@angular/core';
import { User } from './Model/user.model';
import { Observable } from 'rxjs';
import { HttpClient } from '@angular/common/http';

@Injectable({ providedIn: 'root' })
export class Userservices {
  private baseUrl = 'https://localhost:7187/api/User'; 

  constructor(private http: HttpClient) {}

  // ✅ Get all users
  getAll(): Observable<User[]> {
    return this.http.get<User[]>(`${this.baseUrl}/GetAllUsers`);
  }

  // ✅ Add new user
  addUser(addUser: User) {
    console.log("Request data:", addUser);
    return this.http.post(`${this.baseUrl}/CreateUser`, addUser);
  }

  // ✅ Get user by id
  getUserById(id: number): Observable<User> {
    return this.http.get<User>(`${this.baseUrl}/GetUserById/${id}`);
  }

  // ✅ Update user (DTO only)
  updateUser(id: number, dto: any): Observable<any> {
    return this.http.put(`${this.baseUrl}/UpdateUser/${id}`, dto);
  }

  // ✅ Delete user
  deleteUser(id: number): Observable<any> {
    return this.http.delete(`${this.baseUrl}/DeleteUser/${id}`);
  }
}
