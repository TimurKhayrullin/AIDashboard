async function sendQuery() {
    const input = document.getElementById('queryInput');
    const btn = document.getElementById('searchBtn');
    const loading = document.getElementById('loading');
    const resultsArea = document.getElementById('resultsArea');

    btn.disabled = true;
    loading.classList.remove('hidden');
    resultsArea.innerHTML = '';

    try {
        const response = await fetch('http://localhost:8080/api/query', {
            method: 'POST',
            headers: { 'Content-Type': 'application/json' },
            body: JSON.stringify({ text: input.value })
        });

        const data = await response.json();
        console.log("Full Response:", data); // Debugging

        if (!data.results || data.results.length === 0) {
            resultsArea.innerHTML = '<p>No results found.</p>';
        } else {
            // 1. DYNAMIC HEADERS
            // Grab the keys from the first object to serve as table headers
            const columns = Object.keys(data.results[0]);
            
            let html = `<table><thead><tr>`;
            columns.forEach(col => {
                // Capitalize first letter for prettier headers
                html += `<th>${col.charAt(0).toUpperCase() + col.slice(1)}</th>`;
            });
            html += `</tr></thead><tbody>`;

            // 2. DYNAMIC ROWS
            // Loop through every row
            data.results.forEach(row => {
                html += `<tr>`;
                // For each row, loop through the columns we identified above
                columns.forEach(col => {
                    const value = row[col] !== null ? row[col] : ''; // Handle nulls
                    html += `<td>${value}</td>`;
                });
                html += `</tr>`;
            });

            html += '</tbody></table>';
            resultsArea.innerHTML = html;
        }
    } catch (error) {
        console.error(error);
        resultsArea.innerHTML = `<p style="color:red">Error: ${error.message}</p>`;
    }

    btn.disabled = false;
    loading.classList.add('hidden');
}