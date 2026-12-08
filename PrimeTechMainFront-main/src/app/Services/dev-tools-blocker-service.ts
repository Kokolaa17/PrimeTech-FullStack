import { isPlatformBrowser } from '@angular/common';
import { Injectable, Inject, PLATFORM_ID } from '@angular/core'; 
@Injectable({
  providedIn: 'root',
})
export class DevToolsBlockerService {
  constructor(@Inject(PLATFORM_ID) private platformId: Object) {}

  init(): void {
    // if (!isPlatformBrowser(this.platformId)) return;

    // document.addEventListener('contextmenu', (e) => e.preventDefault());

    // document.addEventListener('keydown', (e: KeyboardEvent) => {
    //   if (
    //     e.key === 'F12' ||
    //     (e.ctrlKey && e.shiftKey && (e.key === 'I' || e.key === 'C' || e.key === 'J')) ||
    //     (e.ctrlKey && e.key === 'U')
    //   ) {
    //     e.preventDefault();
    //   }
    // });
  }
}