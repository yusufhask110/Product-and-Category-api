import { Component, EventEmitter, Input, OnInit, Output, SimpleChanges } from '@angular/core';
import { FormBuilder, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { MessageService } from 'primeng/api';
import { Product } from '../../Model/product';
import { ProductService } from '../../product-services';
import { ActivatedRoute, Router } from '@angular/router';
import { ButtonModule } from 'primeng/button';
import { InputTextModule } from 'primeng/inputtext';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { CategoryService } from '../../Categoryservices';
import { ListboxModule } from 'primeng/listbox';

@Component({
  selector: 'app-product-form',
  standalone: true,
  imports: [
    CommonModule,
    ReactiveFormsModule,
    FormsModule,
    InputTextModule,
    ButtonModule,
    ListboxModule,
  ],
  templateUrl: './product-form.html',
  styleUrls: ['./product-form.scss'],
  providers: [MessageService]
})
export class ProductForm implements OnInit {
  @Input() selectedProduct: Product | null = null;
  @Output() onSave = new EventEmitter<void>();

  form!: FormGroup;
  categories: any[] = [];

  constructor(
    private fb: FormBuilder,
    private service: ProductService,
    private categoryService: CategoryService,
    private messageService: MessageService,
    private router: Router,
    private route: ActivatedRoute
  ) {}

  ngOnInit() {
    this.form = this.fb.group({
      productId: [0],
      productName: ['', Validators.required],
      price: [0, Validators.required],
      categoryId: [null, Validators.required]
    });

    this.loadCategories();

    const id = this.route.snapshot.paramMap.get('id');
    if (id) {
      const productId = +id;
      this.service.getAll().subscribe((res: any) => {
        let productsArray: any[] = Array.isArray(res) ? res : (Array.isArray(res.$values) ? res.$values : []);
        const product = productsArray.find(p => p.productId === productId);
        if (product) this.form.patchValue(product);
      });
    }
  }

  ngOnChanges(changes: SimpleChanges) {
    if (changes['selectedProduct'] && this.selectedProduct) {
      this.form.patchValue({
        productId: this.selectedProduct.productId,
        productName: this.selectedProduct.productName,
        price: this.selectedProduct.price,
        categoryId: this.selectedProduct.categoryId
      });
    }
  }

  // 🔹 Save / Update product
  saveProduct() {
    if (!this.form.valid) {
      this.messageService.add({
        severity: 'warn',
        summary: 'Form Invalid',
        detail: 'Please fill all required fields'

      });
      return;
    }

    const product = { ...this.form.value };

    // 🔹 Fix: categoryId ko number me convert karo
    product.categoryId = Number(product.categoryId);

    if (product.productId && product.productId > 0) {
      // 🔹 Update
      this.service.updateprodct(product.productId, product).subscribe({
        next: () => {
          this.messageService.add({ severity: 'success', summary: 'Updated', detail: 'Product updated successfully' });
          this.router.navigate(['/ProductList']);
        },
        error: (err) => {
          console.error('Update error:', err);
          this.messageService.add({ severity: 'error', summary: 'Error', detail: 'Update failed' });
        }
      });
    } else {
      // 🔹 Create
      delete product.productId;
      this.service.add(product).subscribe({
        next: () => {
          this.messageService.add({ severity: 'success', summary: 'Saved', detail: 'Product created successfully' });
          this.router.navigate(['/ProductList']);
        },
        error: (err) => {
          console.error('Creation error:', err);
          this.messageService.add({ severity: 'error', summary: 'Error', detail: 'Creation failed' });
        }
      });
    }
  }


  // 🔹 Load categories dropdown
  loadCategories() {
    this.categoryService.getAll().subscribe((res: any) => {
      this.categories = Array.isArray(res.$values) ? res.$values : (Array.isArray(res) ? res : [res]);
    });
  }


}
