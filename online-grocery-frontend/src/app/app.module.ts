import { BrowserModule } from '@angular/platform-browser';
import { NgModule } from '@angular/core';
import { HttpClientModule, HTTP_INTERCEPTORS } from '@angular/common/http';
import { ReactiveFormsModule, FormsModule } from '@angular/forms';

import { AppRoutingModule } from './app-routing.module';
import { AppComponent } from './app.component';
import { LoginComponent } from '../../../angularpp/src/app/components/login/login.component';
import { ProductListComponent } from '../../../angularpp/src/app/components/product-list/product-list.component';
import { CartComponent } from '../../../angularpp/src/app/components/cart/cart.component';
import { OrderHistoryComponent } from '../../../angularpp/src/app/components/order-history/order-history.component';
import { OrderFormComponent } from '../../../angularpp/src/app/components/order-form/order-form.component';
import { NavbarComponent } from '../../../angularpp/src/app/components/navbar/navbar.component';
import { JwtInterceptor } from './interceptors/jwt.interceptor';

@NgModule({
  declarations: [
    AppComponent,
    LoginComponent,
    ProductListComponent,
    CartComponent,
    OrderHistoryComponent,
    OrderFormComponent,
    NavbarComponent
  ],
  imports: [
    BrowserModule,
    HttpClientModule,
    ReactiveFormsModule,
    FormsModule,
    AppRoutingModule
  ],
  providers: [
    {
      provide: HTTP_INTERCEPTORS,
      useClass: JwtInterceptor,
      multi: true
    }
  ],
  bootstrap: [AppComponent]
})
export class AppModule { }
