document.addEventListener("DOMContentLoaded", async () => {
    const photosDiv = document.getElementById("photos");
    const eventsDiv = document.getElementById("events");


    const response = await fetch("/api/Celebrities");
    const celebs = await response.json();

    celebs.forEach(c => {
        const img = document.createElement("img");
        img.src = `/api/Celebrities/photo/${c.reqPhotoPath}`;
        img.onclick = () => loadEvents(c.id, c.fullName);
        photosDiv.appendChild(img);
    });

    async function loadEvents(id, name) {
        const resp = await fetch(`/api/Lifeevents/Celebrities/${id}`);
        const events = await resp.json();
        eventsDiv.innerHTML = "";
        events.forEach(e => {
            const p = document.createElement("p");
            p.innerText = `${name} \t ${e.date} \t ${e.description}`;
            eventsDiv.appendChild(p);
        });
    }
});