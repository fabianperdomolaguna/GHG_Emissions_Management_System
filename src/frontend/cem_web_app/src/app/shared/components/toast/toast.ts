import {
  ChangeDetectionStrategy,
  Component,
  ElementRef,
  effect,
  inject,
  viewChild,
} from '@angular/core';
import { MatIconModule } from '@angular/material/icon';
import { ToastService } from '@core/services/toast.service';

@Component({
  selector: 'app-toast',
  imports: [MatIconModule],
  templateUrl: './toast.html',
  styleUrl: './toast.css',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class Toast {
  readonly toast = inject(ToastService);

  private readonly box = viewChild<ElementRef<HTMLElement>>('toastBox');

  constructor() {
    effect(() => {
      const box = this.box()?.nativeElement;
      if (!box) {
        return;
      }
      if (this.toast.message() && !box.matches(':popover-open')) {
        box.showPopover();
      } else if (!this.toast.message() && box.matches(':popover-open')) {
        box.hidePopover();
      }
    });
  }
}
