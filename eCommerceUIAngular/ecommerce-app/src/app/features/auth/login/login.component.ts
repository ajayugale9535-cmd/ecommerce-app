import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ReactiveFormsModule, FormBuilder, Validators } from '@angular/forms';
import { RouterModule, Router } from '@angular/router';
import { AuthService } from '../../../core/services/auth.service';

@Component({
  selector: 'app-login',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule, RouterModule], // ← fixes formGroup error
  templateUrl: './login.component.html'
})
export class LoginComponent {
  form = this.fb.group({
    emailOrMobile: ['', Validators.required],
    password: ['', Validators.required]
  });

  error = '';
  blocked = false;

  constructor(
    private fb: FormBuilder,
    private auth: AuthService,
    private router: Router
  ) {}

  submit() {
    if (this.form.invalid) { this.form.markAllAsTouched(); return; }
    const { emailOrMobile, password } = this.form.value;

    this.auth.login(emailOrMobile!, password!).subscribe({
      next: (res: any) => {
        if (res.success) this.router.navigate(['/shop']);
      },
      error: (err: any) => {
        if (err.status === 429) {
          this.blocked = true;
          this.error = 'Too many failed attempts. Try again in 1 minute.';
          setTimeout(() => { this.blocked = false; this.error = ''; }, 60000);
        } else {
          this.error = err.error?.message || 'Invalid credentials.';
        }
      }
    });
  }

  get f() { return this.form.controls; }
}