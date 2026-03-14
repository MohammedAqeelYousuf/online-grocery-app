import { Component, OnInit } from '@angular/core';
import { FormBuilder, FormGroup, Validators } from '@angular/forms';
import { Router } from '@angular/router';
import { AuthService } from '../../../../../online-grocery-frontend/src/app/services/auth.service';

@Component({
  selector: 'app-login',
  templateUrl: './login.component.html',
  styleUrls: ['./login.component.css']
})
export class LoginComponent implements OnInit {
  loginForm: FormGroup;
  loading = false;
  submitted = false;
  errorMessage = '';
  showPassword = false;

  demoCredentials = [
    { role: 'Admin', username: 'admin', password: 'admin123' },
    { role: 'Customer', username: 'customer', password: 'customer123' }
  ];

  constructor(
    private formBuilder: FormBuilder,
    private authService: AuthService,
    private router: Router
  ) {
    this.loginForm = this.formBuilder.group({
      username: ['', [Validators.required]],
      password: ['', [Validators.required, Validators.minLength(6)]]
    });
  }

  ngOnInit(): void {}

  get f() {
    return this.loginForm.controls;
  }

  onSubmit(): void {
    this.submitted = true;
    this.errorMessage = '';

    if (this.loginForm.invalid) {
      return;
    }

    this.loading = true;
    const credentials = {
      username: this.f.username.value,
      password: this.f.password.value
    };

    this.authService.login(credentials).subscribe(
      (response) => {
        this.loading = false;
        this.router.navigate(['/products']);
      },
      (error) => {
        this.errorMessage = 'Invalid username or password. Please try again.';
        this.loading = false;
      }
    );
  }

  fillDemoCredentials(username: string, password: string): void {
    this.loginForm.patchValue({
      username: username,
      password: password
    });
  }

  togglePasswordVisibility(): void {
    this.showPassword = !this.showPassword;
  }
}
