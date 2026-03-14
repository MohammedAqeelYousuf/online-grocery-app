import { NgModule } from '@angular/core';
import { Routes, RouterModule } from '@angular/router';
import { LoginComponent } from '../../../angularpp/src/app/components/login/login.component';
import { ProductListComponent } from '../../../angularpp/src/app/components/product-list/product-list.component';
import { CartComponent } from '../../../angularpp/src/app/components/cart/cart.component';
import { OrderFormComponent } from '../../../angularpp/src/app/components/order-form/order-form.component';
import { OrderHistoryComponent } from '../../../angularpp/src/app/components/order-history/order-history.component';
import { AuthGuard } from './guards/auth.guard';

const routes: Routes = [
  { path: '', redirectTo: '/login', pathMatch: 'full' },
  { path: 'login', component: LoginComponent },
  { path: 'products', component: ProductListComponent, canActivate: [AuthGuard] },
  { path: 'cart', component: CartComponent, canActivate: [AuthGuard] },
  { path: 'order-form', component: OrderFormComponent, canActivate: [AuthGuard] },
  { path: 'order-history', component: OrderHistoryComponent, canActivate: [AuthGuard] },
  { path: '**', redirectTo: '/login' }
];

@NgModule({
  imports: [RouterModule.forRoot(routes)],
  exports: [RouterModule]
})
export class AppRoutingModule { }
