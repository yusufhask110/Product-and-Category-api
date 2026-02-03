import { Component, OnInit, ChangeDetectorRef } from '@angular/core';
import { TableModule } from 'primeng/table';
import { CategoryService } from '../../Categoryservices';
import { ConfirmationService, MessageService } from 'primeng/api';
import { FormsModule, ReactiveFormsModule } from '@angular/forms';
import { ButtonModule } from 'primeng/button';
import { InputTextModule } from 'primeng/inputtext';
import { RouterModule, Router } from '@angular/router';
import { Category } from '../../Model/category';
import { AuthService } from '../../authservices';
import { CommonModule } from '@angular/common';

@Component({
  selector: 'app-category-list',
  imports: [TableModule, FormsModule, ReactiveFormsModule, ButtonModule, InputTextModule, RouterModule, CommonModule],
  templateUrl: './category-list.html',
  styleUrls: ['./category-list.scss']
})
export class CategoryList implements OnInit {
  categories: Category[] = [];
  selectedCategory: Category | null = null;

  constructor(
    private service: CategoryService,
    private messageService: MessageService,
    private confirmationService: ConfirmationService,
    private cdr: ChangeDetectorRef,
    private router: Router,
    public authService: AuthService,   // inject
  ) {}

  ngOnInit() {
    this.loadCategories();
    this.refreshCategoryList();
  }

  loadCategories() {
    this.service.getAll().subscribe((data) => {
      this.categories = (data as any).$values;
    });
  }

editCategory(category: Category) {
  this.router.navigate(['/category-form', category.categoryId]);
}



  deleteCategory(id: number) {
    if (confirm('Are you sure you want to delete this category?') ) {
      this.service.delete(id).subscribe(() => {
        this.refreshCategoryList();
        
      });
    }
  }

  refreshCategoryList() {
    this.service.getAll().subscribe({
      next: (res) => {
        const data = (res as any).$values || res;

        const cleanData = data.map((item: any) => ({
          categoryId: item.categoryId ?? 0,
          categoryName: item.categoryName,
          description: item.description
        }));

        this.categories = [...cleanData];
        this.selectedCategory = null;
        this.cdr.detectChanges();
      },
      error: (err) => {
        console.error('Error loading categories:', err);
      }
    });
  }
}
