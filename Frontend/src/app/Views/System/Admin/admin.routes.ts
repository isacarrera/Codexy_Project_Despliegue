import { Routes } from '@angular/router';
import { AdminScreenComponent } from './admin-screen/admin-screen.component';
import { AdminDashboardComponent } from './admin-dashboard/admin-dashboard.component';


export const ADMIN_ROUTES: Routes = [
  {
    path: '',
    component: AdminScreenComponent,
    children: [
      { path: 'dashboard', component: AdminDashboardComponent },
      { path: '', redirectTo: 'dashboard', pathMatch: 'full' }
    ]
  }
];
