import { CommonModule } from '@angular/common';
import { Component, inject, signal } from '@angular/core';
import { finalize } from 'rxjs';

import { ReportDownloadService } from './report-download.service';

@Component({
  selector: 'app-report-download',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './report-download.component.html'
})
export class ReportDownloadComponent {
  private readonly reportDownloadService = inject(ReportDownloadService);

  protected readonly isDownloading = signal(false);
  protected readonly message = signal('');

  protected downloadPdf(): void {
    this.download('pdf');
  }

  protected downloadExcel(): void {
    this.download('excel');
  }

  private download(format: 'pdf' | 'excel'): void {
    this.isDownloading.set(true);
    this.message.set('');

    const request = format === 'pdf'
      ? this.reportDownloadService.downloadSalesPdf()
      : this.reportDownloadService.downloadSalesExcel();

    request
      .pipe(finalize(() => this.isDownloading.set(false)))
      .subscribe({
        next: () => this.message.set(`Sales report ${format.toUpperCase()} download started.`),
        error: () => this.message.set(`Unable to download the ${format.toUpperCase()} report.`)
      });
  }
}
