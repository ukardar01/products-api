import { Component, inject } from '@angular/core';
import { ToastService } from './toast.service';

@Component({
  selector: 'app-toast-host',
  standalone: true,
  template: `
    <div class="toasts" aria-live="polite">
      @for (toast of toasts.toasts(); track toast.id) {
        <div class="toast" [class.error]="toast.kind === 'error'" role="status">
          <span>{{ toast.message }}</span>
          <button type="button" (click)="toasts.dismiss(toast.id)" aria-label="Dismiss notification">×</button>
        </div>
      }
    </div>
  `,
  styles: `
    .toasts {
      position: fixed;
      top: 16px;
      right: 16px;
      z-index: 20;
      display: grid;
      gap: 8px;
      width: min(320px, calc(100vw - 32px));
    }

    .toast {
      display: flex;
      justify-content: space-between;
      gap: 12px;
      align-items: start;
      padding: 12px 14px;
      background: #1d6b3a;
      color: #fff;
      box-shadow: 0 8px 20px rgba(0, 0, 0, 0.16);
    }

    .toast.error {
      background: #a32020;
    }

    .toast button {
      border: 0;
      background: transparent;
      color: inherit;
      font-size: 18px;
      line-height: 1;
      cursor: pointer;
      padding: 0;
    }
  `
})
export class ToastHostComponent {
  readonly toasts = inject(ToastService);
}
