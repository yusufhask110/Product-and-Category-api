import { Component } from '@angular/core';
import { AuthService } from '../../app/authservices';
import { Router } from '@angular/router';
import { FormsModule, NgForm } from '@angular/forms';
import { CommonModule } from '@angular/common';
import { MessageService } from 'primeng/api';
import { ToastModule } from 'primeng/toast';

@Component({
  selector: 'app-home',
  standalone: true,
  imports: [
    FormsModule,
    CommonModule,
    ToastModule
  ],
  providers: [MessageService, AuthService],
  templateUrl: './home.html',
  styleUrls: ['./home.scss']
})
export class HomeComponent {
  userName: string | null = null;   // component ka variable

  // ---- Login Data ----
  loginData = { email: '', password: '' };

  // ---- Signup Data ----
  signupData = { username: '', email: '', password: '', role: 'User' };

  // ---- Toggle Mode ----
  isLoginMode = true;

  constructor(
    private authService: AuthService,
    private router: Router,
    private messageService: MessageService
  ) {}

  // ---- LOGIN ----
  onLogin(loginForm: NgForm) {
{

  this.authService.userName$.subscribe(name => {
    this.userName = name;
  })
    
  }


    this.authService.login(this.loginData).subscribe({
      next: (res: any) => {
        localStorage.setItem('token', res.token);

        this.messageService.add({
          severity: 'success',
          summary: 'Login Successful',
          detail: 'Welcome back!'
          
        });
        

        // Reset login form
        this.loginData = { email: '', password: '' };
        loginForm.resetForm();
        

        this.router.navigate(['/CategoryList']);
      },
      error: () => {
        this.messageService.add({
          severity: 'error',
          summary: 'Login Failed',
          detail: 'Invalid credentials'
        });
      }
    });
  }

  // ---- SIGNUP ----
  onSignup(signupForm: NgForm) {
    this.authService.signup(this.signupData).subscribe({
      next: () => {
        this.messageService.add({
          severity: 'success',
          summary: 'Signup Successful',
          detail: 'User registered successfully!'
        });

        // Reset signup form
        this.signupData = { username: '', email: '', password: '', role: 'User' };
        signupForm.resetForm({ role: 'User' });

        //  Auto switch to login form
        this.isLoginMode = true;
      },
      error: (err) => {
        this.messageService.add({
          severity: 'error',
          summary: 'Signup Failed',
          detail: err.error || 'Something went wrong!'
        });
      }
    });
  }
}
