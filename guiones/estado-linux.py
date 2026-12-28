# Corre dentro de un servidor Linux agregado en Conexiones (llega por SSH, no se instala). Solo lee: una linea JSON cada 10 segundos.
import json, os, subprocess, time


def cpu():
    v = [int(x) for x in open("/proc/stat").readline().split()[1:9]]
    return sum(v), v[3] + v[4]


def contenedores():
    """Docker es opcional: None si no hay o si el usuario no tiene permiso para verlo."""
    try:
        r = subprocess.run(["docker", "ps", "-a", "--format", "{{.Names}}|{{.State}}|{{.Status}}"], stdout=subprocess.PIPE, stderr=subprocess.DEVNULL, universal_newlines=True, timeout=20)
    except (OSError, subprocess.TimeoutExpired):
        return None
    if r.returncode:
        return None
    d = {}
    for l in r.stdout.splitlines():
        nombre, estado, detalle = l.split("|", 2)
        d[nombre] = "enfermo" if "(unhealthy)" in detalle or estado in ("restarting", "dead") else "bien" if estado == "running" else "detenido"
    return d


def lee():
    d = {}
    m = {l.split(":")[0]: int(l.split()[1]) for l in open("/proc/meminfo")}
    usada = m["MemTotal"] - m.get("MemAvailable", m["MemFree"])
    d["mem"] = round(100 * usada / m["MemTotal"])
    d["mem_gb"] = round(usada / 1048576, 1)
    s = os.statvfs("/")
    usado = (s.f_blocks - s.f_bfree) * s.f_frsize
    d["disco"] = round(100 * usado / max(1, usado + s.f_bavail * s.f_frsize))
    d["disco_gb"] = round(usado / 1e9)
    d["encendido"] = int(float(open("/proc/uptime").read().split()[0]))
    d["reinicio"] = os.path.exists("/var/run/reboot-required")
    d["cont"] = contenedores()
    return d


a = cpu()
time.sleep(0.5)
while True:
    b = cpu()
    d = lee()
    d["cpu"] = round(100 * (1 - (b[1] - a[1]) / max(1, b[0] - a[0])))
    a = b
    try:
        print(json.dumps(d), flush=True)
    except OSError:
        os._exit(0)
    time.sleep(10)
