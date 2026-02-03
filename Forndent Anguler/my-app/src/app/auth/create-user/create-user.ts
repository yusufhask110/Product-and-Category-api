import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ReactiveFormsModule, FormBuilder, FormGroup, Validators } from '@angular/forms';
import { MessageService } from 'primeng/api';
import { User } from '../../Model/user.model';
import { Userservices } from '../../userservices';
import { ActivatedRoute, Router } from '@angular/router';

@Component({
  selector: 'app-create-user',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule],
  providers: [MessageService],
  templateUrl: './create-user.html',
  styleUrls: ['./create-user.scss']
})
export class CreateUserComponent implements OnInit {
  userForm!: FormGroup;
  userId: number | null = null; // store edit userId

  constructor(
    private fb: FormBuilder,
    private service: Userservices,
    private messageService: MessageService,
    private route: ActivatedRoute,
    private router: Router
  ) {}

  ngOnInit(): void {
    this.userForm = this.fb.group({
      userId: [''],
      userName: ['', Validators.required],
      email: ['', [Validators.required, Validators.email]],
      role: ['User', Validators.required]
    });

    // ✅ Check if edit mode
    this.route.paramMap.subscribe(params => {
      const id = params.get('id');
      if (id) {
        this.userId = +id;
        this.loadUser(this.userId);
      }
    });
  }

  // ✅ Load user details for edit
  loadUser(id: number) {
    this.service.getUserById(id).subscribe({
      next: (user: User) => {
        this.userForm.patchValue(user);
        console.log("Editing user:", user);
      },
      error: err => {
        console.error("Failed to load user", err);
      }
    });
  }

  // ✅ Submit form (create / update)
  submit() {
    if (this.userForm.invalid) return;

    // ✅ Create DTO for backend
    const dto = {
      userName: this.userForm.value.userName,
      email: this.userForm.value.email,
      role: this.userForm.value.role
    };

    if (this.userId) {
      // Edit mode
      this.service.updateUser(this.userId, dto).subscribe({
        next: () => {
          this.messageService.add({
            severity: 'success',
            summary: 'Updated',
            detail: 'User updated successfully!'
          });
          this.router.navigate(['/UserList']);
        },
        error: err => {
          console.error(err);
          this.messageService.add({
            severity: 'error',
            summary: 'Failed',
            detail: 'Update failed!'
          });
        }
      });
    } else {
      // Create mode
      this.service.addUser(this.userForm.value).subscribe({
        next: () => {
          this.messageService.add({
            severity: 'success',
            summary: 'Created',
            detail: 'User created successfully!'
          });
          this.router.navigate(['/UserList']);
        },
        error: err => {
          console.error(err);
          this.messageService.add({
            severity: 'error',
            summary: 'Failed',
            detail: 'Creation failed!'
          });
        }
      });
    }
  }
}
