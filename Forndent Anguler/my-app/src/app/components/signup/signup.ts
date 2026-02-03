// import { Component } from '@angular/core';
// import { AuthService } from '../../authservices';
// import { FormsModule, NgForm } from '@angular/forms';
// import { ListboxModule } from 'primeng/listbox';
// import { CommonModule } from '@angular/common';
// import { ToastModule } from 'primeng/toast';
// import { MessageService } from 'primeng/api';

// @Component({
//   selector: 'app-signup',
//   standalone: true,
//   imports: [FormsModule, ListboxModule, CommonModule, ToastModule],
//   providers: [MessageService],
//   templateUrl: './signup.html',
//   styleUrls: ['./signup.scss']
// })
// export class SignupComponent {
//   user: any = {
//     username: '',
//     email: '',
//     password: '',
//     Role: 'User' // default role
//   };

//   roles = [
//     { label: 'User', value: 'User' },
//     { label: 'Admin', value: 'Admin' },
//     { label: 'SuperAdmin', value: 'SuperAdmin' }
//   ];

//   constructor(private authService: AuthService, private messageService: MessageService) {}

//   signup(form: NgForm) {
//     if (!form.valid) {
//       this.messageService.add({ severity: 'warn', summary: 'Warning', detail: 'Form is invalid!' });
//       return;
//     }

//     this.authService.signup(this.user).subscribe({
//       next: () => {
//         // ✅ Success message
//         this.messageService.add({ severity: 'success', summary: 'Success', detail: 'Signup successful!' });
//         // ✅ Form reset
//         form.resetForm({ Role: 'User' });
//       },
//       error: (err) => {
//         console.error(err);
//         this.messageService.add({ severity: 'error', summary: 'Error', detail: 'Signup failed!' });
//       }
//     });
//   }
// }
