import { Component, OnInit } from '@angular/core';
import { FormBuilder, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { CategoryService } from '../../Categoryservices';
import { MessageService } from 'primeng/api';
import { Router, ActivatedRoute } from '@angular/router';
import { InputTextModule } from 'primeng/inputtext';
import { ButtonModule } from 'primeng/button';
import { CommonModule } from '@angular/common';

@Component({
  selector: 'app-category-form',
  standalone: true,
  imports: [ReactiveFormsModule, InputTextModule, ButtonModule, CommonModule],
  templateUrl: './category-form.html',
  styleUrls: ['./category-form.scss'],
  providers: [MessageService]
})
export class CategoryFormComponent implements OnInit {

  // Reactive form declare
  form!: FormGroup;

  constructor(
    private fb: FormBuilder,
    private service: CategoryService,
    private messageService: MessageService,
    private router: Router,
    private route: ActivatedRoute
  ) {}

  ngOnInit() {
    //  Form initialize with validators
    this.form = this.fb.group({
      categoryId: [0],
      categoryName: ['', Validators.required],
      description: ['', Validators.required]
    });

    //If edit, patch data
    const categoryId = this.route.snapshot.paramMap.get('id');
    if (categoryId) {
      this.service.getAll().subscribe((res: any[]) => {
        const cat = res.find(c => c.categoryId == +categoryId);
        if (cat) {
          this.form.patchValue(cat);
        }
      });
    }
  }

  // Save category
  saveCategory() {
    if (this.form.invalid) {
      this.messageService.add({ severity: 'error', summary: 'Error', detail: 'Category Name is required' });
      return;
    }

    const cat = this.form.value;

    if (cat.categoryId && cat.categoryId > 0) {
      // Update
      this.service.update(cat.categoryId, cat).subscribe({
        next: () => {
          this.messageService.add({ severity: 'success', summary: 'Updated', detail: 'Category updated successfully' });
          this.router.navigate(['/CategoryList']);
        },
        error: () => {
          this.messageService.add({ severity: 'error', summary: 'Error', detail: 'Update failed' });
        }
      });
    } else {
      // Create
      delete cat.categoryId;
      this.service.add(cat).subscribe({
        next: () => {
          this.messageService.add({ severity: 'success', summary: 'Saved', detail: 'Category created successfully' });
          this.router.navigate(['/CategoryList']);
        },
        error: () => {
          this.messageService.add({ severity: 'error', summary: 'Error', detail: 'Creation failed' });
        }
      });
    }
  }
}
