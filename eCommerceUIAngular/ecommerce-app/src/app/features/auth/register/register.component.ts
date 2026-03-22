import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ReactiveFormsModule, FormBuilder, Validators, AbstractControl } from '@angular/forms';
import { RouterModule, Router } from '@angular/router';
import { AuthService } from '../../../core/services/auth.service';

@Component({
  selector: 'app-register',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule, RouterModule],
  templateUrl: './register.component.html'
})
export class RegisterComponent {
  form = this.fb.group({
    email: ['', [Validators.required, Validators.email]],
    mobileNumber: ['', [
      Validators.required,
      Validators.pattern(/^[69]\d{7}$/)
    ]],
    password: ['', [
      Validators.required,
      Validators.pattern(/^(?=.*[A-Z])(?=.*\d)(?=.*[!@#$*&])[A-Za-z\d!@#$*&]{8,12}$/)
    ]],
    confirmPassword: ['', Validators.required],
    agreeTerms: [false, Validators.requiredTrue]
  }, { validators: this.passwordsMatch });

  serverError = '';
  success = false;

  constructor(
    private fb: FormBuilder,
    private auth: AuthService,
    private router: Router
  ) {}

  private passwordsMatch(group: AbstractControl) {
    const pw  = group.get('password')?.value;
    const cpw = group.get('confirmPassword')?.value;
    return pw === cpw ? null : { mismatch: true };
  }

  submit() {
    if (this.form.invalid) { this.form.markAllAsTouched(); return; }
    this.auth.register(this.form.value).subscribe({
      next: (res: any) => {
        if (res.success) {
          this.success = true;
          setTimeout(() => this.router.navigate(['/auth/login']), 1500);
        }
      },
      error: (err: any) => {
        this.serverError = err.error?.message || 'Registration failed.';
      }
    });
  }

  get f() { return this.form.controls; }
}