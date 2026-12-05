export class ReportFilterDTO {
  statusIds?: number[];
  typeIds?: number[];
  isFixed?: boolean | null;

  /** ISO date (yyyy-MM-dd); the API requires this field. */
  periodStart: string = '';

  /** ISO date (yyyy-MM-dd); when omitted the API uses the current moment. */
  periodEnd?: string | null;

  includeArchived: boolean = false;
}
