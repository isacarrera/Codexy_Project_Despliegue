import { Component } from '@angular/core';
import { AdminHeaderComponent } from "../../../../Components/System/Admin/admin-header/admin-header.component";
import { AdminSidebarComponent } from "../../../../Components/System/Admin/admin-sidebar/admin-sidebar.component";
import { RouterOutlet } from '@angular/router';

@Component({
	selector: 'app-admin-screen',
	imports: [AdminHeaderComponent, AdminSidebarComponent, RouterOutlet],
	templateUrl: './admin-screen.component.html',
	styleUrl: './admin-screen.component.css'
})
export class AdminScreenComponent {
	isSidebarExpanded: boolean = false;

	onToggleSidebar(): void {
		this.isSidebarExpanded = !this.isSidebarExpanded;
	}
	expandSidebar(): void {
		this.isSidebarExpanded = true;
	}
}
