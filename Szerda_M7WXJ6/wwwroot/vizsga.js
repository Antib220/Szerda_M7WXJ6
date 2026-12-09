let euroArfolyam = 0;
let vendegek = [];

    function edzesekMegjelenitese() {
        edzesekBetoltese().then(edzesek => {
            let lista = document.getElementById("edzesLista");
            lista.innerHTML = "";

            for (let e of edzesek) {
                let kartya = document.createElement("div");
                kartya.className = "kartya";

                let kep = document.createElement("img");
                kep.src = e.kepUrl;
                kartya.appendChild(kep);

                let cim = document.createElement("h3");
                cim.innerText = e.megnevezes;
                kartya.appendChild(cim);

                let edzo = document.createElement("p");
                edzo.innerText = "Edző: " + e.edzoNev;
                kartya.appendChild(edzo);

                let ar = document.createElement("p");
                ar.innerText = e.ar + " Ft";
                if (euroArfolyam > 0) {
                    ar.innerText += " (" + (e.ar * euroArfolyam).toFixed(2) + " €)";
                }
                kartya.appendChild(ar);

                let helyek = document.createElement("p");
                helyek.innerText = "Foglalt: " + e.foglalt + " / " + e.kapacitas;
                if (e.foglalt >= e.kapacitas) {
                    helyek.className = "tele";
                }
                kartya.appendChild(helyek);

                lista.appendChild(kartya);
            }
        });
    }

    edzesekMegjelenitese();

    function vendegTablaRajzolasa() {
        let tabla = document.getElementById("vendegTabla");
        let kereses = document.getElementById("kereso").value.toLowerCase();
        tabla.innerHTML = "";

        for (let v of vendegek) {
            if (!v.nev.toLowerCase().includes(kereses)) continue;

            let telefon = "-";
            if (v.telefon) {
                telefon = v.telefon.replace(/^\+36(\d{2})(\d{3})(\d{4})$/, "+36 $1 $2 $3");
            }

            let sor = document.createElement("tr");
            sor.innerHTML =
                "<td>" + v.nev + "</td>" +
                "<td>" + v.email + "</td>" +
                "<td>" + telefon + "</td>" +
                "<td>" + v.berletTipus + "</td>";
            tabla.appendChild(sor);
        }
    }

    function vendegekMegjelenitese() {
        vendegekBetoltese().then(adatok => {
        vendegek = adatok;
        vendegTablaRajzolasa();
        });
    }

    document.getElementById("kereso").addEventListener("input", vendegTablaRajzolasa);

        fetch("https://api.open-meteo.com/v1/forecast?latitude=47.50&longitude=19.04&current=temperature_2m,wind_speed_10m")
            .then(x => x.json())
            .then(adat => {
                document.getElementById("idojaras").innerText =
                    "Budapest: " + adat.current.temperature_2m + " °C, szél: " + adat.current.wind_speed_10m + " km/h";
            });

        fetch("https://api.frankfurter.dev/v1/latest?base=HUF&symbols=EUR")
            .then(x => x.json())
            .then(adat => {
                euroArfolyam = adat.rates.EUR;
                document.getElementById("arfolyam").innerText =
                    "1 € = " + (1 / euroArfolyam).toFixed(2) + " Ft";
                edzesekMegjelenitese();
            });

    vendegekMegjelenitese();