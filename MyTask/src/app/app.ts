import { Component, inject, OnInit, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import {
  NavigationEnd,
  Router,
  RouterLink,
  RouterLinkActive,
  RouterOutlet,
} from '@angular/router';
import { filter } from 'rxjs/operators';
import { AuthService } from './services/auth.service';
import { MatIconModule } from '@angular/material/icon';

@Component({
  selector: 'app-root',
  imports: [
    CommonModule,
    MatIconModule,
    RouterOutlet,
    RouterLink,
    RouterLinkActive,
  ],
  templateUrl: './app.html',
  styleUrl: './app.scss',
})
export class App implements OnInit {
  protected readonly title = signal('MyTask');

  private readonly router = inject(Router);
  private readonly themeKey = 'mytask-theme';

  readonly isAuthPage = signal(false);
  readonly isLightMode = signal(false);

  constructor(public authService: AuthService) {}

  ngOnInit(): void {
    this.restoreTheme();

    this.isAuthPage.set(this.router.url.startsWith('/auth'));

    this.router.events
      .pipe(filter((event): event is NavigationEnd => event instanceof NavigationEnd))
      .subscribe((event) => {
        this.isAuthPage.set(event.urlAfterRedirects.startsWith('/auth'));
      });

    this.checkLogIn();
  }

  toggleDarkMode(): void {
    const light = !this.isLightMode();
    this.isLightMode.set(light);

    if (typeof document !== 'undefined') {
      document.documentElement.classList.toggle('light-mode', light);
    }

    try {
      if (typeof localStorage !== 'undefined') {
        localStorage.setItem(this.themeKey, light ? 'light' : 'dark');
      }
    } catch {
      // Storage can be unavailable in private mode; the theme still works for this session.
    }
  }

  checkLogIn(): void {
    this.authService.CheckLogin().subscribe({
      next: () => {
        if (this.router.url.startsWith('/auth')) {
          this.router.navigate(['/']);
        }
      },
      error: () => {
        this.router.navigate(['/auth']);
      },
    });
  }

  private restoreTheme(): void {
    if (typeof document === 'undefined') {
      return;
    }

    let saved: string | null = null;

    try {
      if (typeof localStorage !== 'undefined') {
        saved = localStorage.getItem(this.themeKey);
      }
    } catch {
      saved = null;
    }

    const light = saved === 'light';
    this.isLightMode.set(light);
    document.documentElement.classList.toggle('light-mode', light);
  }
}
