import { Component, OnInit, ChangeDetectorRef } from "@angular/core";
import { Router, RouterModule } from "@angular/router";
import { ConfirmationService, ConfirmEventType, MessageService } from "primeng/api"; 
import { Userservices } from "../../userservices";
import { AuthService } from "../../authservices";
import { User } from "../../Model/user.model";
import { CommonModule } from "@angular/common";
import { ButtonModule } from "primeng/button";
import { InputTextModule } from "primeng/inputtext";
import { FormsModule, ReactiveFormsModule } from "@angular/forms";
import { TableModule } from "primeng/table";
import { ToastModule } from "primeng/toast";

@Component({
  selector: "app-user-list",
  templateUrl: "./User-List.html",   // sirf string
  styleUrls: ["./User-List.scss"],  

    standalone: true,   // Standalone
  imports: [
    CommonModule,
    RouterModule,
    ButtonModule,
    InputTextModule,
    ReactiveFormsModule,
    TableModule,
    FormsModule, CommonModule,
    ToastModule,  
    
  ],
   providers: [MessageService, ConfirmationService]   //  Provide services
})
export class UserList implements OnInit {
  users: User[] = [];       
  selectedUser: User | null = null;

  constructor(
    private userServices: Userservices,
    private messageService: MessageService,
    private cdr: ChangeDetectorRef,
    private router: Router,
    public authService: AuthService,
    private ConfirmationService: ConfirmationService
  ) {}

  ngOnInit() {
    this.loadUsers();
  }

  // Load all users
  loadUsers() {
    this.userServices.getAll().subscribe({
      
      next: (res: any) => {
         console.log(res);   
     
        const rawData = Array.isArray(res?.$values)
          ? res.$values
          : Array.isArray(res)
          ? res
          : [];

        this.users = rawData.map((item: any) => ({
          userId: item.userId,
          userName: item.userName, 
          email: item.email,
          role: item.role,
        }));

        this.cdr.detectChanges(); // force update UI agar async delay ho
      },
      error: (err) => {
        console.error("Error while loading users:", err);
        this.messageService.add({
          severity: "error",
          summary: "Failed",
          detail: "Could not load users",
        });
      },
    });
  }

  // Edit user
  editUser(user: User) {
    this.router.navigate(['/create-user', user.userId]);
  }



  // Delete user
  deleteUser(id: number) {
  if (window.confirm("Are you sure you want to delete this user?")) {
    this.userServices.deleteUser(id).subscribe({
      next: () => {
        this.messageService.add({
          severity: 'success',
          summary: 'Deleted',
          detail: 'User deleted successfully'
        });
        this.loadUsers();
      },
      error: () => {
        this.messageService.add({
          severity: 'error',
          summary: 'Failed',
          detail: 'Could not delete user'
        });
      }
    });
  } else {
    this.messageService.add({
      severity: 'info',
      summary: 'Cancelled',
      detail: 'Delete cancelled'
    });
  }
}

}

