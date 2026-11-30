import { HttpClientModule } from '@angular/common/http';
import { NgModule, provideBrowserGlobalErrorListeners } from '@angular/core';
import { BrowserModule } from '@angular/platform-browser';
import { AppRoutingModule } from './app-routing-module';
import { App } from './app';
import { FileUpload } from './file-upload/file-upload';
import { Dropdown } from './dropdown/dropdown';
import { FormsModule } from '@angular/forms';

@NgModule({
  declarations: [App, FileUpload, Dropdown],
  imports: [BrowserModule, HttpClientModule, AppRoutingModule, FormsModule],
  providers: [provideBrowserGlobalErrorListeners()],
  bootstrap: [App],
})

export class AppModule {
  color: string = 'green';
}
