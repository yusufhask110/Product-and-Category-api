import { bootstrapApplication } from '@angular/platform-browser';
import { AppComponent } from './app/app';
import { routes } from './app/app.routes';
import { provideRouter } from '@angular/router';
import { provideHttpClient, withInterceptors } from '@angular/common/http';
import { provideAnimations } from '@angular/platform-browser/animations';
import { MessageService, ConfirmationService } from 'primeng/api';
import { providePrimeNG } from 'primeng/config';
import lara from '@primeuix/themes/aura';
import { AuthInterceptor } from './app/interceptors/auth-interceptor';

bootstrapApplication(AppComponent, {
  providers: [ 
    provideAnimations() ,
    provideRouter(routes),
    
    // ✅ HttpClient ke liye sirf interceptor attach karna
    provideHttpClient(
      withInterceptors([AuthInterceptor])
    ),

    MessageService,
    ConfirmationService,

    providePrimeNG({
      theme: { preset: lara }
    })
    
  ]
})
.catch(err => console.error(err));
