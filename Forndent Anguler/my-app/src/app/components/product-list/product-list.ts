import { Component, OnInit, ChangeDetectorRef } from '@angular/core';
import { Product } from '../../Model/product';
import { ProductService } from '../../product-services';
import { CategoryService } from '../../Categoryservices';
import { ConfirmationService, MessageService } from 'primeng/api';
import { TableModule } from 'primeng/table';
import { FormsModule, ReactiveFormsModule } from '@angular/forms';
import { ButtonModule } from 'primeng/button';
import { InputTextModule } from 'primeng/inputtext';
import { CommonModule } from '@angular/common';
import { Router, RouterModule } from '@angular/router';
import { AuthService } from '../../authservices';
import { ToastModule } from 'primeng/toast';

//------------------//










@Component({
  selector: 'app-product-list',
  templateUrl: './product-list.html',
  styleUrls: ['./product-list.scss'],
  standalone: true,
  imports: [
    CommonModule,
    RouterModule,
    ButtonModule, InputTextModule, ReactiveFormsModule,
    TableModule,
    FormsModule, ToastModule, TableModule
  ],
  providers: [MessageService, ConfirmationService]
})
export class ProductList implements OnInit {

  Products: Product[] = [];  //product list
  selectedProduct: Product | null = null;

  categories: any[] = [];          // Category list
  selectedCategoryId: number = 0;  // Default All

  constructor(
    private productService: ProductService,
    private categoryService: CategoryService,
    private messageService: MessageService,
    private confirmationService: ConfirmationService,
    private cdr: ChangeDetectorRef,
    private router: Router,
    public authService: AuthService, 
  ) {}

 ngOnInit(): void {
  this.loadCategories();
  this.loadProduct(); // By default saare products load kar do
   
}

loadCategories() {
  this.categoryService.getAll().subscribe((res: any) => {
    this.categories = Array.isArray(res.$values) ? res.$values : (Array.isArray(res) ? res : [res]);
  });
}

loadProduct() {
  this.productService.getAll().subscribe((res: any) => {
    let raw: any[] = [];
    if (Array.isArray(res)) {
      raw = res;
    } else if (res && Array.isArray(res.$values)) {
      raw = res.$values;
    }
    this.Products = raw.map((item: any) => ({
      productId: item.productId,
      productName: item.productName,
      price: item.price,
      categoryId: item.categoryId
    }));
  });
}

loadProductsByCategory() {
  if (this.selectedCategoryId == 0) {
    this.loadProduct(); // Agar 0 (All) select hua to full list laao
    return;
  }

  this.productService.getProductsByCategoryId(this.selectedCategoryId).subscribe({
    next: (data: any) => {
      let raw: any[] = [];
      if (Array.isArray(data)) {
        raw = data;
      } else if (data && Array.isArray(data.$values)) {
        raw = data.$values;
        
      }

      this.Products = raw.map((item: any) => ({
        productId: item.productId,
        productName: item.productName,
        price: item.price,
        categoryId: item.categoryId
      }));
    },
    error: err => {
      console.error('Error loading products for category', this.selectedCategoryId, err);
      this.Products = [];
    }
  });
}

 editProduct(product: Product) {
    this.router.navigate(['/productForm', product.productId]);
    
}


  // Delete product
  deleteProduct(id: number) {
    if (confirm('Are you sure you want to delete this product?')) {
      this.productService.deleteProduct(id).subscribe(() => {
        
        this.loadProduct();
          this.messageService.add({
          severity: 'success',
          summary: 'Deleted',
          detail: 'User deleted successfully'
      });

    }
 ) }

  
  }
}