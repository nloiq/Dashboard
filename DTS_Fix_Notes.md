# DTS View Fix Notes

## Page
- File: Views/Home/DTS.cshtml
- Section: Trainee Evaluation and Event Categories charts

## Issue
After the "Trainee Evaluation" heading, the page appeared empty and only scrolled.

## Fix Applied
- Wrapped each chart canvas in a container with explicit height.
- Used `position: relative` + `height: 300px` for Chart.js rendering.
- Added safe chart initialization checks before creating charts.

## Current Working Pattern
```html
<div style="position: relative; height: 300px; ...">
  <canvas id="evalChart"></canvas>
</div>
```

## JavaScript Pattern
```javascript
const evalChartCanvas = document.getElementById('evalChart');
if (evalChartCanvas) {
  const ctx1 = evalChartCanvas.getContext('2d');
  new Chart(ctx1, { /* options */ });
}
```

## Reminder
If charts disappear again, verify the parent container has explicit height and `maintainAspectRatio: false` in Chart.js options.
