import { Routes } from '@angular/router';
import { ProductList } from './components/product-list/product-list';
import { CategoryList } from './components/category-list/category-list';

import { CategoryFormComponent } from './components/category-form/category-form';
import { from } from 'rxjs';
import { ProductForm } from './components/product-form/product-form';
// import { SignupComponent } from './components/signup/signup';
// import { LoginComponent } from './components/login/login';
import { HomeComponent } from './home/home';
import { AuthGuard } from './auth/auth-guard';
import { CreateUserComponent } from './auth/create-user/create-user';
import { UserList } from './components/user-List/user-list';
import { createComponent } from '@angular/core';

export const routes: Routes = [
  // Home ko default route banate hain
  { path: 'home', component: HomeComponent },

   
 
 

  { path: 'CategoryList', component: CategoryList, canActivate: [AuthGuard] },

{ path: 'category-form/:id', component: CategoryFormComponent, canActivate:[AuthGuard], data: { roles: ['Admin','SuperAdmin'] }},
{ path: 'category-form', component: CategoryFormComponent,canActivate:[AuthGuard],data: { roles: ['Admin','SuperAdmin'] }} , 

  
  { path: 'ProductList', component: ProductList, canActivate:[AuthGuard]},

   { path: 'productForm', component: ProductForm,canActivate:[AuthGuard],  data: { roles: ['Admin','SuperAdmin'] }},       // Create new
  { path: 'productForm/:id', component: ProductForm,canActivate:[AuthGuard],  data: { roles: ['Admin','SuperAdmin'] }}, 
  
 { path: 'UserList', component: UserList,canActivate:[AuthGuard],  data: { roles: ['Admin','SuperAdmin'] } },
  { path: 'create-user', component: CreateUserComponent,canActivate:[AuthGuard],  data: { roles: ['Admin','SuperAdmin'] } },
   { path: 'create-user/:id', component: CreateUserComponent,canActivate:[AuthGuard],  data: { roles: ['Admin','SuperAdmin'] }},

   { path: '', redirectTo: 'home', pathMatch: 'full' },
// Edit existing
 
];
