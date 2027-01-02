import { Component, OnInit, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule, FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { Employee } from '../../models/employee';
import { EmployeeService } from '../../services/employee.service';

@Component({
  selector: 'app-employees',
  standalone: true,
  imports: [CommonModule, FormsModule, ReactiveFormsModule],
  templateUrl: './employees.html',
  styleUrl: './employees.css'
})
export class Employees implements OnInit {
  private empService = inject(EmployeeService);
  private fb = inject(FormBuilder);

  employees: Employee[] = [];
  loading = false;
  errorMsg = '';
  search = '';
  page = 1;
  editingId: number | null = null;

  form = this.fb.group({
    fullName: ['', Validators.required],
    email: ['', [Validators.required, Validators.email]],
    departmentId: [1, Validators.required],
    jobPositionId: [1, Validators.required]
  });

  ngOnInit(): void {
    this.loadEmployees();
  }

  loadEmployees(): void {
    this.loading = true;
    this.errorMsg = '';
    this.empService.getEmployees(this.search, this.page, 10).subscribe({
      next: (res) => {
        this.employees = Array.isArray(res) ? res : (res?.items || res?.data || []);
        this.loading = false;
      },
      error: (err) => {
        this.loading = false;
        this.errorMsg = err?.status === 401 ? 'Unauthorized. Please login first.' : 'Could not load employees from API.';
      }
    });
  }

  saveEmployee(): void {
    if (this.form.invalid) {
      this.errorMsg = 'Please fill all required fields with a valid email.';
      return;
    }
    this.errorMsg = '';

    const raw = this.form.getRawValue();
    const payload: Partial<Employee> = {
      fullName: (raw.fullName ?? '').trim(),
      email: (raw.email ?? '').trim(),
      departmentId: Number(raw.departmentId ?? 1),
      jobPositionId: Number(raw.jobPositionId ?? 1)
    };

    if (this.editingId !== null) {
      this.empService.updateEmployee(this.editingId, payload).subscribe({
        next: () => {
          this.cancelEdit();
          this.loadEmployees();
        },
        error: (err) => {
          this.errorMsg = err?.status === 403 ? 'Admin role required to update.' : 'Update failed.';
        }
      });
    } else {
      this.empService.addEmployee(payload).subscribe({
        next: () => {
          this.form.reset({ departmentId: 1, jobPositionId: 1 });
          this.loadEmployees();
        },
        error: (err) => {
          this.errorMsg = err?.status === 403 ? 'Admin role required to add.' : 'Add failed.';
        }
      });
    }
  }

  startEdit(emp: Employee): void {
    this.editingId = emp.id;
    this.form.patchValue({
      fullName: emp.fullName,
      email: emp.email,
      departmentId: emp.departmentId ?? 1,
      jobPositionId: emp.jobPositionId ?? 1
    });
  }

  cancelEdit(): void {
    this.editingId = null;
    this.form.reset({ departmentId: 1, jobPositionId: 1 });
  }

  confirmDelete(id: number): void {
    if (!confirm('Delete this employee?')) return;
    this.empService.deleteEmployee(id).subscribe({
      next: () => this.loadEmployees(),
      error: (err) => {
        this.errorMsg = err?.status === 403 ? 'Admin role required to delete.' : 'Delete failed.';
      }
    });
  }
}