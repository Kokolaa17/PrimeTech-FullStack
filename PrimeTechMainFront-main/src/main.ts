import { bootstrapApplication } from '@angular/platform-browser';
import { appConfig } from './app/app.config';
import { App } from './app/app';
import { register as registerSwiperElements } from 'swiper/element/bundle'; 
import { APP_INITIALIZER } from '@angular/core'; 
import { DevToolsBlockerService } from './app/Services/dev-tools-blocker-service'; 

registerSwiperElements();

const extendedConfig = {
  ...appConfig,
  providers: [
    ...(appConfig.providers || []),
    {
      provide: APP_INITIALIZER,
      useFactory: (blockerService: DevToolsBlockerService) => () => blockerService.init(),
      deps: [DevToolsBlockerService],
      multi: true
    }
  ]
};

bootstrapApplication(App, extendedConfig)
  .catch((err) => console.error(err));