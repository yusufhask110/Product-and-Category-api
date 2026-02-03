import { Injectable } from '@angular/core';
import { CanActivate, Router, ActivatedRouteSnapshot } from '@angular/router';
import { AuthService } from '../../app/authservices';

@Injectable({
  providedIn: 'root'
})
export class AuthGuard implements CanActivate {
  constructor(private authService: AuthService, private router: Router) {}

  canActivate(route: ActivatedRouteSnapshot): boolean {
    // Check login first
    if (!this.authService.isLoggedIn()) {
      this.router.navigate(['/home']);
      return false;
    }

    // ✅ Check roles from route data
    const expectedRoles = route.data['roles'] as Array<string>;
    const userRole = this.authService.getRole();

    if (expectedRoles && expectedRoles.length > 0) {
      if (!userRole || !expectedRoles.includes(userRole)) {
        this.router.navigate(['/unauthorized']); // unauthorized page
        return false;
      }
    }

    return true;
  }
}
