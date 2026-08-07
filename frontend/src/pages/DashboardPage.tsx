import { useEffect, useState } from "react";
import { getDashboard } from "../api/dashboard";
import { extractErrorMessage } from "../api/client";
import type { AdminDashboardDto } from "../types";

export function DashboardPage() {
  const [summary, setSummary] = useState<AdminDashboardDto | null>(null);
  const [error, setError] = useState<string | null>(null);

  useEffect(() => {
    getDashboard()
      .then(setSummary)
      .catch((err) => setError(extractErrorMessage(err)));
  }, []);

  return (
    <div>
      <div className="page-header">
        <h1>Dashboard</h1>
      </div>

      {error && <div className="alert alert--error">{error}</div>}

      {summary && (
        <div className="stat-grid">
          <StatCard label="Total students" value={summary.totalStudents} />
          <StatCard label="Total teachers" value={summary.totalTeachers} />
          <StatCard label="Present today" value={summary.presentToday} />
          <StatCard label="Fever alerts today" value={summary.feverAlertsToday} alert />
          <StatCard label="Meal refusals today" value={summary.mealRefusalsToday} alert />
          <StatCard label="Meal logs today" value={summary.totalMealLogs} />
          <StatCard label="Notifications sent today" value={summary.notificationsSentToday} />
        </div>
      )}
    </div>
  );
}

function StatCard({ label, value, alert }: { label: string; value: number; alert?: boolean }) {
  return (
    <div className={alert ? "stat-card stat-card--alert" : "stat-card"}>
      <div className="stat-card__label">{label}</div>
      <div className="stat-card__value">{value}</div>
    </div>
  );
}
