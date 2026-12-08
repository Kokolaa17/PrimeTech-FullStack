import { inject } from "@angular/core";
import { ActivatedRouteSnapshot, CanActivateFn, Router } from "@angular/router";

const ROLE_MAP: { [key: number]: string } = {
  0: "user",
  1: "admin",
  2: "manager",
  3: "guest",
};

export const roleGuard: CanActivateFn = (route: ActivatedRouteSnapshot) => {
  const router = inject(Router);

  let user: any = null;
  const userString = localStorage.getItem("user");

  if (!userString) {
    user = { role: "guest" };
  } else {
    try {
      user = JSON.parse(userString);
    } catch (error) {
      user = { role: "guest" };
    }
  }

  try {
    const allowedRoles = (route.data?.["roles"] as string[]) || [];
    const allowedRolesLower = allowedRoles.map((role) => role.toLowerCase());

    let userRoleStr = "";

    if (typeof user?.role === "number") {
      userRoleStr = ROLE_MAP[user.role] || "";
    } else if (typeof user?.role === "string") {
      userRoleStr = user.role.toLowerCase();
    }

    if (userRoleStr && allowedRolesLower.includes(userRoleStr)) {
      return true;
    }

    return false;
  } catch (error) {
    return false;
  }
};