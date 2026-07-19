import { HttpClient, HttpHeaders, HttpResponse } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable, map } from 'rxjs';

import { environment } from '../../environments/environment';

type SalesReportFormat = 'pdf' | 'excel';

@Injectable({
  providedIn: 'root'
})
export class ReportDownloadService {
  private readonly http = inject(HttpClient);
  private readonly apiBaseUrl = environment.apiBaseUrl;

  downloadSalesPdf(): Observable<void> {
    return this.downloadSalesReport('pdf');
  }

  downloadSalesExcel(): Observable<void> {
    return this.downloadSalesReport('excel');
  }

  private downloadSalesReport(format: SalesReportFormat): Observable<void> {
    const endpoint = `${this.apiBaseUrl}/reports/sales/${format}`;
    const fallbackFileName = format === 'pdf' ? 'sales-report.pdf' : 'sales-report.xlsx';

    return this.http
      .get(endpoint, {
        observe: 'response',
        responseType: 'blob'
      })
      .pipe(
        map((response) => {
          const fileName = this.getFileName(response.headers, fallbackFileName);
          this.saveFile(response, fileName);
        })
      );
  }

  private getFileName(headers: HttpHeaders, fallbackFileName: string): string {
    const disposition = headers.get('content-disposition');
    const utf8Match = disposition?.match(/filename\*=UTF-8''([^;]+)/i);
    if (utf8Match?.[1]) {
      return decodeURIComponent(utf8Match[1]);
    }

    const asciiMatch = disposition?.match(/filename=\"?([^\";]+)\"?/i);
    return asciiMatch?.[1] ?? fallbackFileName;
  }

  private saveFile(response: HttpResponse<Blob>, fileName: string): void {
    if (!response.body) {
      throw new Error('The report download returned an empty file.');
    }

    const objectUrl = URL.createObjectURL(response.body);
    const link = document.createElement('a');
    link.href = objectUrl;
    link.download = fileName;
    link.click();
    link.remove();
    URL.revokeObjectURL(objectUrl);
  }
}
