import { Component } from '@angular/core';
import { AuthService } from '../../authservices';
import {  Router } from '@angular/router';
import { FormsModule } from '@angular/forms';
import { CommonModule } from '@angular/common';

@Component({
  selector: 'app-login',
  imports: [FormsModule, CommonModule],
  templateUrl: './login.html',
  styleUrl: './login.scss'
})
export class LoginComponent {
  credentials: any = {};

  constructor(
    private authService: AuthService,
    private router: Router // ✅ Correct type
  ) {}

  login() {
    this.authService.login(this.credentials).subscribe(
      (res: any) => {
        localStorage.setItem('token', res.token);
        this.router.navigate(['/categories']);  // ✅ Navigate to category list (update route as needed)
      },
      () => {
        alert("Invalid login");
      }
    );
  }

  ngOnInit() {
  if (this.authService.isLoggedIn()) {
    this.router.navigate(['/categories']);
  }
}
}