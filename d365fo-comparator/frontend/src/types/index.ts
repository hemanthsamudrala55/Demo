export interface EnvironmentConfig {
  key: string;
  displayName: string;
  baseUrl: string;
  tenantId: string;
  clientId: string;
  secretRef: string;
  companyId: string;
}

export interface ConnectionStatus {
  key: string;
  status: 'connected' | 'failed' | 'connecting';
  displayName: string;
  d365Version?: string;
  companyId?: string;
  tokenExpiresAt?: string;
  errorMessage?: string;
}

export interface FieldInfo {
  name: string;
  label: string;
  type: string;
  isMandatory: boolean;
}

export interface MetadataResult {
  tableName: string;
  tableLabel: string;
  primaryKey: string;
  resolvedAs: string;
  fields: FieldInfo[];
}

export interface FieldDiff {
  fieldName: string;
  env1Value: string | null;
  env2Value: string | null;
}

export interface ChangedRecord {
  key: string;
  differences: FieldDiff[];
}

export interface MissingRecord {
  key: string;
  record: Record<string, unknown>;
}

export interface ObjectComparisonResult {
  objectName: string;
  totalEnv1: number;
  totalEnv2: number;
  matchedCount: number;
  changedCount: number;
  missingInEnv1Count: number;
  missingInEnv2Count: number;
  hasDifferences: boolean;
  changedRecords: ChangedRecord[];
  missingInEnv1: MissingRecord[];
  missingInEnv2: MissingRecord[];
}

export interface ComparisonRun {
  runId: string;
  status: string;
  startedAt: string;
  completedAt: string;
  results: ObjectComparisonResult[];
}
