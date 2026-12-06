import { Routes } from '@angular/router';
import { KanbanBoardComponent } from './components/kanban-board/kanban-board';
import { AuthenticationComponent } from './components/authentication/authentication';
import { SettingsComponent } from './components/settings/settings.component';
import { ChangePasswordComponent } from './components/change-password/change-password.component';
import { ReportsComponent } from './components/reports/reports';
import { TemplatesComponent } from './components/templates/templates';
import { TemplateEditorComponent } from './components/templates/template-editor';

export const routes: Routes = [
    {path: '', component: KanbanBoardComponent},
    {path: 'auth', component: AuthenticationComponent},
    {path: 'reports', component: ReportsComponent},
    {path: 'templates/new', component: TemplateEditorComponent},
    {path: 'templates/:id/edit', component: TemplateEditorComponent},
    {path: 'templates', component: TemplatesComponent, pathMatch: 'full'},
    {path: 'settings', component: SettingsComponent},
    {path: 'changepass', component: ChangePasswordComponent},
    //{ path: "**", redirectTo: "/"}
];
