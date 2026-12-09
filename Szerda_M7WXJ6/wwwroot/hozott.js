function edzesekBetoltese() {
    return fetch("api/edzesek").then(x => x.json());
}

function edzesBetoltese(id) {
    return fetch("api/edzesek/" + id).then(x => x.json());
}

function vendegekBetoltese() {
    return fetch("api/vendegek").then(x => x.json());
}

function foglalasokBetoltese() {
    return fetch("api/foglalasok").then(x => x.json());
}
