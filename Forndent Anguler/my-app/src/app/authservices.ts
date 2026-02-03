import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { BehaviorSubject, Observable, tap } from 'rxjs';
import { User } from './Model/user.model';

@Injectable({
  providedIn: 'root'
})
export class AuthService {
  private apiUrl = 'https://localhost:7187/api/Auth';

  //  BehaviorSubject banaya (username track karne ke liye)
  private userNameSubject = new BehaviorSubject<string | null>(this.getUserName());
  
  userName$ = this.userNameSubject.asObservable();

  

  constructor(private http: HttpClient) {}

  // Login
  login(data: any): Observable<any> {
    return this.http.post(`${this.apiUrl}/login`, data).pipe(
      tap((res: any) => {

        

        if (res && res.token) {
          localStorage.setItem('token', res.token);
          localStorage.setItem('role', res.role);
          localStorage.setItem('userName', res.userName);

          // turant update kar do subject me
   this.userNameSubject.next(res.userName);
        }
      })
    );
  }

  // Signup
  signup(data: any): Observable<any> {
    return this.http.post(`${this.apiUrl}/signup`, data);
  }

  updateUser(userId: number, user: User) {
    return this.http.put(`${this.apiUrl}/UpdateUser/${user.userId}`, user);
  }

  isLoggedIn(): boolean {
    return !!localStorage.getItem('token');
  }

  logout() {
    localStorage.removeItem('token');
    localStorage.removeItem('role');
    localStorage.removeItem('userName');
    this.userNameSubject.next(null); 
  }

  getRole(): string | null {
    return localStorage.getItem('role');
  }

  isAdmin(): boolean {
    return this.getRole() === 'Admin';
  }

  isSuperAdmin(): boolean {
    return this.getRole() === 'SuperAdmin';
  }

  isUser(): boolean {
    return this.getRole() === 'User';
  }

  getUserName(): string | null {
    return localStorage.getItem('userName');
  }
}
