import { Component, inject, signal } from "@angular/core";
import { Router } from "@angular/router";
import { ModalService } from "../../Services/modal-service";
import { ApiConnectionService } from "../../Services/api-connection-service";
import { FormControl, FormGroup, ReactiveFormsModule, Validators } from "@angular/forms";
import { LogInInterface } from "../../Interfaces/log-in-interface";
import { ApiResponseInterface } from "../../Interfaces/api-response-interface";
import { TranslateModule } from "@ngx-translate/core";

@Component({
  selector: "app-log-in-modal",
  imports: [ReactiveFormsModule, TranslateModule],
  templateUrl: "./log-in-modal.html",
  styleUrl: "./log-in-modal.scss",
})
export class LogInModal {
  private readonly _router = inject(Router);
  private readonly _modalService = inject(ModalService);
  private readonly _http = inject(ApiConnectionService);

  isLogInSuccessful = signal<boolean | null>(null);
  logInMessage = signal<string>("");
  showPaassword = signal(false);
  failedAttempts = signal(0);

  resetStep = signal<null | "forgot" | "verify" | "change">(null);
  resetToken = signal<string>("");

  forgotForm = new FormGroup({
    email: new FormControl("", [Validators.required, Validators.email]),
  });

  verifyForm = new FormGroup({
    email: new FormControl("", [Validators.required, Validators.email]),
    code: new FormControl("", [Validators.required, Validators.minLength(6)]),
  });

  changeForm = new FormGroup({
    newPassword: new FormControl("", [Validators.required, Validators.minLength(6)]),
    confirmPassword: new FormControl("", [Validators.required]),
  });

  logInForm = new FormGroup({
    email: new FormControl("", [Validators.email, Validators.required]),
    password: new FormControl("", [Validators.required, Validators.minLength(6)]),
  });

  goToRegister(): void {
    this._modalService.closeLogInModal();
    this._router.navigate(["/register"]);
  }

  logIn(): void {
    if (this.logInForm.valid) {
      const logInData = this.logInForm.value;

      this._http.logInUser(logInData as LogInInterface).subscribe({
        next: (response: ApiResponseInterface<any>) => {
          this.logInForm.reset();

          if (response.success) {
            this.failedAttempts.set(0);
            this.isLogInSuccessful.set(true);
            this.logInMessage.set("logIn.messages.success");
            this._modalService.login(response.data);
            setTimeout(() => this._modalService.closeLogInModal(), 3000);
          } else {
            this.isLogInSuccessful.set(false);
            const cleanMessage = response.message?.toLowerCase().trim() ?? "";

            if (cleanMessage.includes("not verified")) {
              this.logInMessage.set("logIn.messages.unverified");
              setTimeout(() => {
                this._modalService.closeLogInModal();
                this._modalService.openVerifyUserModal();
                this._router.navigate(["/"]);
              }, 3000);
            } else {
              this.failedAttempts.update((n) => n + 1);
              this.logInMessage.set("logIn.messages.invalid");
            }
          }
        },
        error: () => {
          this.logInForm.reset();
          this.isLogInSuccessful.set(false);
          this.logInMessage.set("logIn.messages.genericError");
        },
      });
    }
  }

  sendResetCode(): void {
    if (this.forgotForm.valid) {
      this._http.forgotPassword(this.forgotForm.value.email!).subscribe({
        next: () => {
          this.verifyForm.patchValue({ email: this.forgotForm.value.email });
          this.isLogInSuccessful.set(null);
          this.resetStep.set("verify");
        },
        error: () => {
          this.isLogInSuccessful.set(null);
          this.resetStep.set("verify");
        },
      });
    }
  }

  verifyCode(): void {
    if (this.verifyForm.valid) {
      const { email, code } = this.verifyForm.value;
      this._http.verifyResetCode(email!, code!).subscribe({
        next: (response: ApiResponseInterface<string>) => {
          if (response.success) {
            this.resetToken.set(response.data);
            this.resetStep.set("change");
          } else {
            this.isLogInSuccessful.set(false);
            this.logInMessage.set("logIn.messages.invalidCode");
          }
        },
        error: () => {
          this.isLogInSuccessful.set(false);
          this.logInMessage.set("logIn.messages.genericError");
        },
      });
    }
  }

  changePassword(): void {
    const { newPassword, confirmPassword } = this.changeForm.value;

    if (newPassword !== confirmPassword) {
      this.isLogInSuccessful.set(false);
      this.logInMessage.set("logIn.messages.passwordMismatch");
      return;
    }

    if (this.changeForm.valid) {
      this._http.changePassword(this.resetToken(), newPassword!, confirmPassword!).subscribe({
        next: (response: ApiResponseInterface<any>) => {
          if (response.success) {
            this.isLogInSuccessful.set(true);
            this.logInMessage.set("logIn.messages.passwordChanged");
            this.resetStep.set(null);
            this.failedAttempts.set(0);
            setTimeout(() => this.isLogInSuccessful.set(null), 3000);
          }
        },
        error: () => {
          this.isLogInSuccessful.set(false);
          this.logInMessage.set("logIn.messages.genericError");
        },
      });
    }
  }

  openForgotPassword(): void {
    this.resetStep.set("forgot");
    this.isLogInSuccessful.set(null);
    this.logInMessage.set("");
  }

  closeLogIn(): void {
    this._modalService.closeLogInModal();
  }

  toggleShowPassword(): void {
    this.showPaassword.set(!this.showPaassword());
  }
}