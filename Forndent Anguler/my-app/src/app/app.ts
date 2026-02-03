// app.component.ts
import { ChangeDetectorRef, Component, signal } from '@angular/core';
import { Router, RouterOutlet } from '@angular/router';
import { FormsModule, ReactiveFormsModule } from '@angular/forms';
import { CommonModule } from '@angular/common';
import { ButtonModule } from 'primeng/button';
import { ToastModule } from 'primeng/toast';
import { TableModule } from 'primeng/table';
import { RouterModule } from '@angular/router';

import { AuthService } from './authservices';
// import { Component } from '@angular/core';

@Component({
  standalone: true,
  selector: 'app-root',
  imports: [
    ButtonModule,
    ToastModule,
    TableModule,
    ReactiveFormsModule,
    FormsModule,
    RouterOutlet,
    CommonModule,
      RouterModule,
      
       
  ],
  templateUrl: './app.html',
  styleUrls: ['./app.scss'] // ✅ Correct


  
})


export class AppComponent {
  protected readonly title = signal('my-app');

  constructor(public authService: AuthService, private router: Router,  private cd: ChangeDetectorRef) {}

  onLogout() {
    this.authService.logout();
    this.router.navigate(['/home']); // logout ke baad home/login page
   

     window.location.reload(); // logout ke baad refresh
       // ✅ turant update
         
  }
  userName: string | null = null;

ngOnInit(): void {
    // ✅ subscribe to BehaviorSubject
    this.authService.userName$.subscribe(name => {
      this.userName = name;
      this.cd.detectChanges(); // turant update
    });
}
}