import * as T from "./three.js";
const { RoomEnvironment, RoundedBoxGeometry } = T;
const PI = Math.PI, turn = PI * 2, half = PI / 2;
function add(p, o, x = 0, y = 0, z = 0) {
  p.add(o);
  o.position.set(x, y, z);
  return o;
}
const group = (p, ...pos) => add(p, new T.Group(), ...pos);
const mesh = (p, g, m, ...pos) => add(p, new T.Mesh(g, m), ...pos);
const geometries = /* @__PURE__ */ new Map();
function reuse(key, make) {
  if (!geometries.has(key)) geometries.set(key, make());
  return geometries.get(key);
}
const box = (p, w, h, d, r, m, ...pos) => mesh(p, reuse(["b", w, h, d, r].join(), () => new RoundedBoxGeometry(w, h, d, 2, r)), m, ...pos);
const cyl = (p, r, h, m, ...pos) => mesh(p, reuse(["c", r, h].join(), () => new T.CylinderGeometry(r, r, h, 40)), m, ...pos);
const ring = (p, r, t, m, ...pos) => mesh(p, reuse(["r", r, t].join(), () => new T.TorusGeometry(r, t, 9, 52)), m, ...pos);
const mat = (color, metalness = 0.1, roughness = 0.45, opts = {}) => new T.MeshStandardMaterial({ color, metalness, roughness, ...opts });
const blue = mat(1520345, 0.44, 0.28), rim = mat(2379519, 0.52, 0.21), navy = mat(463952, 0.42, 0.38), ink = mat(1053207, 0.4, 0.32), black = mat(197898, 0, 0.7), silver = mat(12567758, 0.92, 0.21), smoke = mat(3355704, 0.76, 0.35), ice = mat(15460831, 0.23, 0.33), glass = mat(135463, 0.55, 0.105), light = mat(14477055, 0.2, 0.3), led = mat(16777215, 0.1, 0.4, { emissive: 9689599 });
function texture(w, h, draw) {
  const c = document.createElement("canvas");
  c.width = w;
  c.height = h;
  draw(c.getContext("2d"), w, h);
  const t = new T.CanvasTexture(c);
  t.anisotropy = 4;
  return t;
}
function print(p, text, w, h, x, y, z, col = "#fff", size = 110) {
  const t = texture(1024, 180, (c, W, H) => {
    c.fillStyle = col;
    c.textAlign = "center";
    c.textBaseline = "middle";
    c.font = "900 " + size + "px Arial";
    c.fillText(text, W / 2, H / 2, W - 10);
  });
  t.colorSpace = T.SRGBColorSpace;
  return mesh(p, new T.PlaneGeometry(w, h), new T.MeshBasicMaterial({ transparent: true, map: t, depthWrite: false }), x, y, z);
}
function front(p, r, h, m, ...pos) {
  let o = cyl(p, r, h, m, ...pos);
  o.rotation.x = half;
  return o;
}
const red = mat(13769250), orange = mat(16735493), yellow = mat(16761607), petrol = mat(22914), alloy = mat(12174024, 0.68, 0.39), gray = mat(5659486, 0.32), white = mat(16447729), green = mat(2083961, 0.25, 0.15, { emissive: 28744 }), rust = mat(11157004), rubber = mat(1448222, 0.04, 0.68);
const both = [-1, 1];
function rod(p, m, r, ...v) {
  const a = new T.Vector3(...v.slice(0, 3)), b = new T.Vector3(...v.slice(3)), c = a.clone().lerp(b, 0.5);
  const o = cyl(p, r, a.distanceTo(b), m, c.x, c.y, c.z);
  o.quaternion.setFromUnitVectors(new T.Vector3(0, 1, 0), b.sub(a).normalize());
  return o;
}
function pipe(p, m, r, ...points) {
  return mesh(p, new T.TubeGeometry(new T.CatmullRomCurve3(points.map((a) => new T.Vector3(...a))), points.length * 7, r, 10, false), m);
}
function shaft(p, r, len, m, ...pos) {
  let o = cyl(p, r, len, m, ...pos);
  o.rotation.z = half;
  return o;
}
function taper(p, r1, r2, len, m, ...pos) {
  let o = mesh(p, new T.CylinderGeometry(r1, r2, len, 56), m, ...pos);
  o.rotation.z = half;
  return o;
}
function wheel(p, x, y, z, r, hub = alloy) {
  let q = group(p, x, y, z);
  q.scale.setScalar(r);
  front(q, 0.849, 0.58, rubber);
  ring(q, 0.82, 0.18, rubber).scale.z = 1.6;
  for (let j = 0; j < 28; j++) {
    const a = j * turn / 28;
    box(q, 0.14, 0.08, 0.42, 0.022, black, 0.969 * Math.cos(a), 0.969 * Math.sin(a), 0).rotation.z = a;
  }
  for (let s of both) {
    front(q, 0.641, 0.045, hub, 0, 0, s * 0.296);
    ring(q, 0.515, 0.035, smoke, 0, 0, s * 0.326);
    front(q, 0.235, 0.085, ink, 0, 0, s * 0.33);
    front(q, 0.118, 0.1, alloy, 0, 0, s * 0.35);
    for (let i = 0; i < 5; i++) {
      let a = i * turn / 5;
      front(q, 0.064, 0.03, gray, 0.348 * Math.sin(a), 0.348 * Math.cos(a), 0.325 * s);
    }
  }
}
function vents(p, x, y, z, width, count = 6, spacing = 0.071, material = black) {
  for (let i = 0; i < count; i++) box(p, width, 0.027, 0.02, 9e-3, material, x, y - spacing * i, z);
}
function badge(p, text, x, y, z, w = 1, m = ink) {
  box(p, w, 0.255, 0.03, 0.013, m, x, y, z);
  print(p, text, w * 0.89, 0.174, x, y, z + 0.017, "#fafaf5", 158);
}
function grip(p, x, y, z, len = 1.1) {
  front(p, 0.072, len, ink, x, y, z);
  for (let s of both) front(p, 0.083, 0.045, gray, x, y, z + s * len * 0.48);
}
function motor(p, x, y, z, k = 1) {
  const q = group(p, x, y, z);
  q.scale.setScalar(k);
  box(q, 1, 0.6, 0.85, 0.11, smoke);
  box(q, 1.08, 0.42, 0.91, 0.14, red, 0, 0.37);
  cyl(q, 0.38, 0.08, ink, 0, 0.59);
  cyl(q, 0.155, 0.06, silver, 0, 0.64);
  cyl(q, 0.136, 0.065, ink, 0, 0.67);
  for (let i = 0; i < 16; i++) {
    const a = i * turn / 16;
    box(q, 0.15, 0.018, 0.032, 6e-3, gray, 0.255 * Math.cos(a), 0.634, 0.255 * Math.sin(a)).rotation.y = -a;
  }
  front(q, 0.284, 0.16, black, 0, 0.018, 0.418);
  front(q, 0.22, 0.025, smoke, 0, 0.018, 0.504);
  front(q, 0.105, 0.04, red, 0, 0.018, 0.518);
  box(q, 0.26, 0.4, 0.7, 0.047, ink, -0.49, 0);
  vents(q, -0.487, 0.105, 0.353, 0.17, 4, 0.059, gray);
}
function bars(p, x, y, z, dx, dy) {
  for (let s of both) rod(p, smoke, 0.047, x, y, s * z, x + dx, y + dy, s * z);
  grip(p, x + dx, y + dy, 0, 2 * z + 0.14);
}
function mower(p) {
  box(p, 2.4, 0.42, 1.57, 0.196, gray, 0.35, 0);
  cyl(p, 0.8, 0.24, smoke, 0.36, 0.158);
  box(p, 1.41, 0.84, 1.14, 0.085, rubber, -1.23, 0.41).rotation.z = -0.12;
  box(p, 1.48, 0.13, 1.18, 0.065, gray, -1.23, 0.84).rotation.z = -0.12;
  for (let i = 0; i < 9; i++) box(p, 0.024, 0.55, 0.013, 6e-3, smoke, -1.75 + i * 0.113, 0.413, 0.575).rotation.z = -0.14;
  motor(p, 0.51, 0.51, 0, 1.23);
  badge(p, "HRX 476", 0.32, 6e-3, 0.79, 0.92);
  for (let s of both) {
    wheel(p, 1.13, -0.166, 0.81 * s, 0.32);
    wheel(p, -0.608, -0.079, 0.81 * s, 0.41);
    rod(p, ink, 0.079, -0.57, 0.11, 0.631 * s, -1.39, 1.024, 0.631 * s);
    front(p, 0.092, 0.147, red, -1.38, 1.012, 0.631 * s);
  }
  bars(p, -1.27, 0.915, 0.631, -1.28, 1.465);
  grip(p, -2.36, 2.304, 0, 1.29);
}
function drill(p) {
  box(p, 1.44, 0.6, 1.06, 0.107, ink, 0.13, -1.25);
  box(p, 1.475, 0.11, 1.065, 0.044, petrol, 0.13, -1.05);
  box(p, 0.21, 0.23, 0.69, 0.067, red, -0.56, -1.124);
  badge(p, "18 V", 0.305, -1.342, 0.532, 0.838, smoke);
  box(p, 1.05, 0.27, 0.87, 0.09, petrol, 0.247, -0.868);
  box(p, 0.63, 1.74, 0.684, 0.195, petrol, 0.276, -0.089).rotation.z = -0.144;
  box(p, 0.485, 1.27, 0.716, 0.137, rubber, 0.32, -0.108).rotation.z = -0.144;
  for (let s of both) for (let i = 0; i < 5; i++) box(p, 0.316, 0.025, 0.02, 8e-3, smoke, 0.326 + i * 0.02, -0.47 + i * 0.154, s * 0.357).rotation.z = 0.21;
  box(p, 0.3, 0.393, 0.44, 0.066, red, -0.02, 0.424).rotation.z = 0.17;
  box(p, 1.833, 1.034, 1.015, 0.29, petrol, 0.362, 1.041);
  shaft(p, 0.453, 0.22, ink, 1.229, 1.041);
  badge(p, "GSB 18V-55", 0.296, 1.05, 0.511, 1.04);
  vents(p, 0.945, 1.196, 0.486, 0.19, 5);
  for (let [x, r, h, m] of [[-0.536, 0.504, 0.18, ink], [-0.655, 0.51, 0.063, red], [-0.9, 0.45, 0.436, smoke], [-1.28, 0.362, 0.456, ink], [-1.566, 0.269, 0.18, alloy], [-1.69, 0.184, 0.087, ink], [-1.745, 0.106, 0.064, black]]) shaft(p, r, h, m, x, 1.041);
  for (let i = 0; i < 32; i++) {
    let a = turn * i / 32;
    for (let [x, r, l] of [[-0.915, 0.45, 0.29], [-1.301, 0.364, 0.35]]) shaft(p, 0.018, l, gray, x, 1.041 + r * Math.cos(a), r * Math.sin(a));
  }
  for (let i = 0; i < 5; i++) box(p, 0.178, 0.035, 0.02, 7e-3, smoke, 0.064 + i * 0.109, -1.17, 0.538);
}
function sander(p) {
  for (let [r, y, h, m] of [[1, -0.77, 0.044, rust], [1, -0.68, 0.145, ink], [0.946, -0.55, 0.14, gray], [0.82, -0.38, 0.22, petrol], [0.634, -0.232, 0.119, rubber], [0.565, 0.14, 0.634, petrol], [0.54, 0.488, 0.123, black]]) cyl(p, r, h, m, 0, y);
  box(p, 1.39, 0.45, 1.177, 0.21, petrol, 0.098, 0.726);
  box(p, 1.323, 0.307, 1.132, 0.15, rubber, 0.08, 0.893);
  box(p, 0.152, 0.184, 0.398, 0.064, red, -0.56, 0.655);
  badge(p, "GEX 125", 0, 0.125, 0.565, 0.845);
  shaft(p, 0.205, 0.8, gray, 1, -0.311);
  box(p, 1.29, 0.552, 0.92, 0.123, petrol, 1.828, -0.276);
  box(p, 1.36, 0.108, 0.98, 0.05, ink, 1.821, 7e-3);
  vents(p, 1.82, -0.135, 0.463, 0.965, 5);
}
function stihl(p) {
  box(p, 1.438, 1.031, 0.904, 0.154, white);
  box(p, 1.238, 0.442, 0.94, 0.13, orange, -0.018, 0.397);
  vents(p, -0.43, 0.166, 0.455, 0.289, 6);
  front(p, 0.098, 0.062, black, 0.471, -0.267, 0.45);
  pipe(p, ink, 0.069, [-0.6, 0.02, -0.23], [-1.47, -0.047, -0.23], [-1.553, -0.462, -0.203], [-0.559, -0.463, -0.203]);
  box(p, 0.251, 0.175, 0.1, 0.041, orange, -0.938, -0.149, -0.211);
  pipe(p, rubber, 0.068, [0.12, -0.381, 0.41], [0.236, 0.852, 0.546], [0.296, 0.902, -0.367], [0.167, -0.262, -0.487]);
}
function saw(p) {
  stihl(p);
  box(p, 0.87, 0.557, 0.146, 0.119, white, 0.461, -0.137, 0.442);
  for (let x of [0.256, 0.516]) front(p, 0.061, 0.071, alloy, x, -0.149, 0.525);
  box(p, 0.102, 0.557, 0.88, 0.037, ink, 0.584, 0.656).rotation.z = -0.261;
  for (let [w, h, d, m] of [[2.964, 0.56, 0.091, smoke], [2.93, 0.497, 0.104, alloy]]) box(p, w, h, d, 0.044, m, 2.137, -0.123, 0.322);
  for (let i = 0; i < 32; i++) for (let s of both) box(p, 0.048, 0.053, 0.107, 8e-3, ink, 0.86 + 0.084 * i, -0.123 + s * 0.275, 0.322).rotation.z = 0.25;
  print(p, "MS 251", 1.104, 0.208, 2.146, -0.125, 0.38, "#303235", 160);
}
function tower(p) {
  for (let s of both) for (let t of both) {
    rod(p, blue, 0.041, s, -2.81, t * 0.679, s, 2.81, t * 0.679);
    box(p, 0.262, 0.064, 0.251, 0.023, ink, s, -2.8, t * 0.679);
  }
  for (let j = 0; j <= 5; j++) {
    const y = -2.526 + j * 1.044;
    for (let s of both) {
      rod(p, blue, 0.033, s, y, -0.68, s, y, 0.68);
      rod(p, alloy, 0.033, -1, y, s * 0.68, 1, y, s * 0.68);
      if (j < 5) {
        rod(p, blue, 0.021, -1, y, s * 0.68, 1, y + 1.044, s * 0.68);
        rod(p, blue, 0.021, 1, y, s * 0.68, -1, y + 1.044, s * 0.68);
        rod(p, alloy, 0.031, s, y + 0.522, -0.68, s, y + 0.522, 0.68);
      }
    }
    if (j === 2 || j === 4) for (let i = -2; i < 3; i++) box(p, 2.04, 0.086, 0.238, 9e-3, yellow, 0, y + 0.045, 0.254 * i);
  }
}
function ladder(p) {
  for (let j = 0; j < 3; j++) {
    let q = group(p, j === 0 ? -0.556 : 0.548, j === 2 ? 1.38 : 0, j === 2 ? 0.06 : 0);
    q.rotation.z = j === 0 ? -0.279 : 0.279;
    for (let s of both) {
      box(q, 0.112, 4.35, 0.105, 0.012, alloy, 0, 0, s * (0.61 - j * 0.073));
      for (let k of both) box(q, 0.135, 0.149, 0.136, 0.014, red, 0, 2.153 * k, s * (0.61 - j * 0.073));
    }
    for (let i = -4; i <= 4; i++) box(q, 0.09, 0.08, 1.21 - j * 0.143, 0.011, silver, 0, 0.465 * i);
    if (j === 0) box(q, 0.167, 0.134, 1.926, 0.023, ink, 0, -2.21);
  }
  for (let s of both) rod(p, red, 0.024, -0.852, -1, 0.58 * s, 0.852, -1, 0.58 * s);
}
function trolley(p, h = 1.6) {
  for (let s of both) {
    wheel(p, -0.34, -1, s * 0.667, 0.331);
    rod(p, alloy, 0.056, -0.35, 0.486, s * 0.391, -0.35, h, s * 0.391);
  }
  grip(p, -0.35, h, 0, 0.98);
}
function washer(p) {
  trolley(p);
  box(p, 1.26, 0.462, 1.23, 0.158, ink, 0, -1);
  box(p, 1.1, 1.969, 1.241, 0.211, yellow, -0.04, -0.069);
  box(p, 0.33, 1.695, 0.86, 0.148, ink, 0.42, -0.066);
  shaft(p, 0.212, 0.13, gray, 0.6, 0.139);
  shaft(p, 0.126, 0.118, yellow, 0.714, 0.14);
  shaft(p, 0.091, 0.231, alloy, 0.685, -0.741);
  badge(p, "K 5", 0.036, 0.32, 0.622, 0.537);
  front(p, 0.389, 1.18, ink, -0.19, 0.87);
  for (let i = 0; i < 9; i++) ring(p, 0.377, 0.052, rubber, -0.19, 0.87, -0.45 + i * 0.111);
  for (let s of both) front(p, 0.455, 0.066, gray, -0.19, 0.87, s * 0.553);
  front(p, 0.135, 0.103, yellow, -0.19, 0.87, 0.608);
  const wand = group(p, -0.279, -9e-3, 0.774);
  wand.rotation.z = 0.174;
  cyl(wand, 0.036, 2.14, ink);
  cyl(wand, 0.063, 0.366, rubber, 0, -0.91);
  box(wand, 0.14, 0.56, 0.106, 0.039, ink, 0, 1.139);
  box(wand, 0.26, 0.18, 0.115, 0.033, yellow, -0.09, 0.926);
}
function vacuum(p) {
  box(p, 1.949, 0.25, 1.71, 0.14, ink, 0, -1);
  for (let s of both) for (let t of both) wheel(p, s * 0.678, -1.191, t * 0.684, s > 0 ? 0.151 : 0.246);
  cyl(p, 0.824, 1.331, gray, 0, -0.32);
  cyl(p, 0.889, 0.163, black, 0, 0.313);
  cyl(p, 0.865, 0.651, smoke, 0, 0.704);
  cyl(p, 0.791, 0.124, gray, 0, 1.042);
  bars(p, -0.088, 1.037, 0.4, 0, 0.242);
  for (let s of both) box(p, 0.175, 0.44, 0.302, 0.048, yellow, 0.84 * s, 0.271);
  badge(p, "NT 30/1", 0, 0.688, 0.865, 0.797);
  front(p, 0.18, 0.191, black, 0, 0.036, 0.852);
  pipe(p, rubber, 0.114, [0, 0.034, 0.905], [0.05, -0.274, 1.371], [0.841, -0.769, 1.23], [1.268, -0.536, 0.284], [1.196, 0.955, 0.111], [0.871, 1.165, -0.418]);
  rod(p, alloy, 0.062, -1.105, -1.25, 0.573, -0.911, 1.447, 0.573);
  box(p, 0.25, 0.115, 1.082, 0.041, ink, -1.117, -1.309, 0.575);
}
function generator(p) {
  box(p, 3.124, 2.067, 1.677, 0.34, red);
  box(p, 0.414, 1.708, 1.472, 0.193, black, 1.423, -0.049);
  box(p, 0.39, 1.64, 1.341, 0.123, gray, -1.43, -0.078);
  for (let i = 0; i < 14; i++) box(p, 0.018, 0.036, 0.951, 6e-3, black, -1.631, 0.523 - i * 0.094);
  box(p, 2.259, 1.424, 0.076, 0.036, red, 0.042, -0.056, 0.832);
  badge(p, "EU22i", -8e-3, 0.151, 0.877, 1.517);
  vents(p, 0.543, -0.334, 0.876, 0.608, 5);
  pipe(p, red, 0.117, [-1.081, 0.901, 0], [-0.832, 1.331, 0], [0.47, 1.331, 0], [0.742, 0.905, 0]);
  shaft(p, 0.128, 1.04, rubber, -0.21, 1.341);
  cyl(p, 0.265, 0.17, ink, 1, 1.043);
  for (let s of both) {
    shaft(p, 0.248, 0.076, blue, 1.653, 0.231, s * 0.341);
    shaft(p, 0.191, 0.08, ink, 1.683, 0.23, s * 0.341);
    shaft(p, 0.082, 0.054, s > 0 ? green : red, 1.65, -0.288, s * 0.326);
    for (let t of both) {
      box(p, 0.4, 0.18, 0.31, 0.05, ink, s * 1.01, -1.071, 0.555 * t);
      front(p, 0.04, 0.055, alloy, s, -0.061 + 0.533 * t, 0.875);
    }
  }
}
function mixer(p) {
  for (let s of both) {
    wheel(p, 1, -1.41, 0.701 * s, 0.313);
    rod(p, gray, 0.07, -0.964, -1.62, 0.35 * s, -0.79, 0.326, 0.824 * s);
    rod(p, gray, 0.07, 1, -1.41, 0.689 * s, 0.783, 0.305, 0.835 * s);
    rod(p, gray, 0.077, -0.89, -0.953, 0.479 * s, 0.936, -0.953, 0.608 * s);
    rod(p, orange, 0.079, -0.829, 0.19, 0.826 * s, 0.84, 0.19, 0.826 * s);
  }
  front(p, 0.069, 1.325, gray, -0.964, -1.636);
  front(p, 0.083, 2.392, gray, 0, 0.301);
  const q = group(p, 0, 0.387);
  q.rotation.z = 0.84;
  const profile = [[0, -0.9], [0.456, -0.858], [0.712, -0.565], [0.864, -0.24], [0.852, 0.146], [0.58, 0.81], [0.57, 0.96], [0.51, 0.96], [0.511, 0.8], [0.79, 0.101], [0.78, -0.31], [0.59, -0.593], [0, -0.771]];
  mesh(q, new T.LatheGeometry(profile.map(([r, y]) => new T.Vector2(r, y)), 68), orange);
  cyl(q, 0.884, 0.091, gray, 0, -0.121);
  for (let i = 0; i < 56; i++) {
    let a = i * turn / 56;
    box(q, 0.071, 0.117, 0.038, 7e-3, smoke, 0.884 * Math.cos(a), -0.123, 0.884 * Math.sin(a)).rotation.y = -a;
  }
  ring(p, 0.514, 0.041, black, 0, 0.301, 1.133);
  for (let i = 0; i < 3; i++) {
    let a = i * turn / 3;
    rod(p, ink, 0.027, 0, 0.301, 1.133, 0.51 * Math.sin(a), 0.301 + 0.51 * Math.cos(a), 1.133);
  }
  box(p, 0.836, 0.816, 0.563, 0.133, orange, 0, 0.31, -1.04);
}
function plate(p) {
  box(p, 2.187, 0.182, 1.477, 0.076, smoke, 0, -0.681);
  box(p, 1.748, 0.387, 1.223, 0.066, yellow, 0, -0.411);
  motor(p, 0.126, 0.046, 0, 1.167);
  for (let s of both) {
    pipe(p, yellow, 0.067, [-0.858, -0.267, 0.556 * s], [-0.656, 0.942, 0.556 * s], [0.626, 0.945, 0.556 * s], [0.857, -0.269, 0.556 * s]);
    front(p, 0.059, 1.16, yellow, 0.5 * s, 0.985);
  }
  bars(p, -0.848, -0.224, 0.27, -1.262, 2.127);
  box(p, 0.294, 0.21, 0.631, 0.061, yellow, -2, 1.71);
  badge(p, "BPU 2540", 0, -0.412, 0.62, 1.07);
}
function heater(p) {
  box(p, 2.664, 0.573, 1.44, 0.184, ink, 0, -0.742);
  for (let s of both) {
    box(p, 0.26, 0.186, 1.17, 0.039, rubber, s, -1.038);
    box(p, 0.154, 0.478, 0.73, 0.027, smoke, 0.783 * s, -0.383);
  }
  shaft(p, 0.674, 2.985, yellow, 0, 0.315);
  shaft(p, 0.639, 0.158, black, -1.518, 0.315);
  for (let i = 1; i < 8; i++) ring(p, 0.079 * i, 0.018, gray, -1.612, 0.315).rotation.y = half;
  for (let i = 0; i < 9; i++) {
    let a = i * turn / 9;
    rod(p, gray, 0.012, -1.619, 0.315, 0, -1.619, 0.315 + 0.62 * Math.sin(a), 0.62 * Math.cos(a));
  }
  shaft(p, 0.633, 0.124, ink, 1.494, 0.315);
  shaft(p, 0.462, 0.035, smoke, 1.558, 0.315);
  shaft(p, 0.386, 0.034, black, 1.582, 0.315);
  for (let s of both) cyl(p, 0.045, 0.23, ink, 0.423 * s, 1.036);
  shaft(p, 0.063, 0.931, ink, 0, 1.147);
  badge(p, "B 35", 0.071, 0.314, 0.675, 1.11);
}
function dryer(p) {
  box(p, 1.902, 2.797, 1.388, 0.136, white);
  box(p, 1.864, 0.991, 0.116, 0.049, ice, 0, -0.818, 0.683);
  box(p, 1.643, 1.235, 0.065, 0.028, ink, 0, 0.57, 0.689);
  for (let i = 0; i < 12; i++) box(p, 1.55, 0.058, 0.081, 0.017, alloy, 0, 1.081 - i * 0.095, 0.732).rotation.x = 0.31;
  box(p, 0.107, 0.606, 0.056, 0.026, glass, 0, -0.839, 0.734);
  box(p, 1.503, 0.028, 0.444, 0.012, ink, 0, 1.402);
  for (let i = 0; i < 4; i++) cyl(p, 0.064, 0.021, i === 0 ? green : gray, -0.51 + i * 0.21, 1.42);
  for (let s of both) {
    box(p, 0.027, 0.194, 0.606, 0.013, gray, s * 0.954, 0.764);
    for (let t of both) wheel(p, 0.732 * t, -1.445, 0.516 * s, 0.14);
  }
}
function compressor(p) {
  shaft(p, 0.735, 2.787, petrol);
  for (let s of both) {
    mesh(p, new T.SphereGeometry(0.737, 48, 32), petrol, s * 1.372).scale.x = 0.466;
    wheel(p, -0.906, -0.665, s * 0.63, 0.357);
  }
  badge(p, "50 L", 0.062, 0, 0.741, 1.37);
  box(p, 1.951, 0.149, 0.879, 0.04, smoke, -0.182, 0.71);
  shaft(p, 0.454, 1.053, ink, -0.532, 1.231);
  for (let i = 0; i < 10; i++) shaft(p, 0.469, 0.046, gray, -0.981 + 0.086 * i, 1.23);
  box(p, 0.61, 0.8, 0.695, 0.102, alloy, 0.326, 1.135);
  for (let i = 0; i < 6; i++) box(p, 0.69, 0.041, 0.762, 0.012, smoke, 0.326, 1.34 + 0.084 * i);
  for (let s of both) {
    front(p, 0.175, 0.115, ink, -0.263 + 0.199 * s, 1.009, 0.513);
    front(p, 0.137, 0.018, white, -0.263 + 0.199 * s, 1.009, 0.578);
    rod(p, red, 9e-3, -0.263 + 0.199 * s, 1.009, 0.592, -0.33 + 0.199 * s, 1.087, 0.592);
  }
  bars(p, 1.306, 0.442, 0.34, 0.681, 0.88);
  box(p, 0.25, 0.362, 0.461, 0.043, black, 1.081, -0.833);
  pipe(p, rust, 0.028, [0.327, 1.607, 0.351], [0.806, 1.636, 0.453], [1.012, 0.536, 0.361]);
}
function welder(p) {
  box(p, 2.331, 1.808, 1.272, 0.119, orange);
  box(p, 0.234, 1.813, 1.286, 0.102, smoke, -1.11);
  box(p, 0.208, 1.826, 1.318, 0.086, ink, 1.149);
  badge(p, "MIG", -0.248, 0.482, 0.641, 1.03);
  vents(p, 0.012, -0.218, 0.64, 1.69, 7);
  for (let s of both) {
    shaft(p, 0.118, 0.089, yellow, 1.271, 0.201, 0.277 * s);
    shaft(p, 0.11, 0.172, alloy, 1.298, -0.434, 0.242 * s);
    box(p, 0.171, 0.194, 0.16, 0.026, ink, s * 0.466, 0.957);
  }
  box(p, 0.082, 0.287, 0.806, 0.036, glass, 1.227, 0.59);
  shaft(p, 0.073, 1.083, ink, 0, 1.047);
  pipe(p, rubber, 0.046, [1.363, -0.419, 0.242], [1.652, -0.985, 0.46], [0.212, -0.992, 1.176], [-0.877, -0.818, 0.949], [-0.281, -0.527, 0.962]);
  rod(p, ink, 0.078, -0.312, -0.536, 0.958, 0.179, -0.418, 0.966);
}
function tiller(p) {
  motor(p, 0, 0.487, 0, 1.12);
  box(p, 0.843, 0.678, 0.672, 0.101, red, 0, -0.179);
  box(p, 0.996, 0.092, 2.045, 0.033, red, 0, -0.243);
  front(p, 0.107, 1.994, gray, 0, -0.764);
  for (let s of both) {
    wheel(p, 0.906, -1.03, s * 0.176, 0.238);
    rod(p, gray, 0.04, 0.912, -1.045, 0.124 * s, 0.284, -0.162, 0.124 * s);
    for (let j = 0; j < 3; j++) {
      let z = s * (0.193 + 0.332 * j);
      front(p, 0.167, 0.112, black, 0, -0.764, z);
      for (let i = 0; i < 4; i++) {
        let b = group(p, 0, -0.764, z);
        b.rotation.z = i * half + j * 0.447;
        box(b, 0.177, 0.466, 0.044, 0.017, smoke, 0, 0.221);
        box(b, 0.175, 0.057, 0.21, 0.019, ink, 0, 0.42, 0.072 * s);
      }
    }
  }
  bars(p, -0.372, -0.179, 0.424, -1.414, 1.92);
  for (let s of both) rod(p, ink, 0.073, -1.744, 1.692, 0.424 * s, -2.163, 1.696, 0.641 * s);
}
function hedge(p) {
  stihl(p);
  box(p, 0.171, 0.887, 1.166, 0.072, ink, 0.852, 0.266).rotation.z = 0.275;
  box(p, 3.519, 0.161, 0.218, 0.048, alloy, 2.397, -0.127);
  box(p, 3.485, 0.065, 0.132, 0.029, black, 2.397, -9e-3);
  for (let i = 0; i < 22; i++) for (let s of both) box(p, 0.093, 0.047, 0.271, 0.012, alloy, 1.03 + 0.144 * i, -0.102, 0.165 * s).rotation.y = s * 0.187;
  for (let i = 0; i < 6; i++) cyl(p, 0.045, 0.045, alloy, 1.112 + i * 0.551, 0.034);
  box(p, 0.196, 0.134, 0.391, 0.038, orange, 4.137, -0.111);
}
function blower(p) {
  shaft(p, 0.566, 1.414, white, -0.436);
  shaft(p, 0.558, 0.61, orange, -0.901);
  shaft(p, 0.536, 0.071, ink, -1.223);
  for (let i = 0; i < 7; i++) ring(p, 0.066 * (i + 1), 0.012, gray, -1.265, 0, 0).rotation.y = half;
  pipe(p, ink, 0.093, [-1.001, 0.348, 0], [-0.805, 0.87, 0], [-0.059, 0.837, 0], [0.191, 0.305, 0]);
  box(p, 0.195, 0.114, 0.135, 0.022, orange, -0.41, 0.701);
  taper(p, 0.506, 0.313, 0.816, ink, 0.627);
  shaft(p, 0.316, 1.932, rubber, 1.962);
  for (let x of [1.046, 1.173, 2.899]) shaft(p, 0.34, 0.089, ink, x);
  taper(p, 0.318, 0.261, 0.474, ink, 3.155);
  shaft(p, 0.23, 0.012, black, 3.398);
  vents(p, -0.872, 0.128, 0.556, 0.416, 5, 0.057);
}
function trailer(p) {
  box(p, 3.191, 0.125, 1.845, 0.023, gray, 0, -0.198);
  for (let s of both) {
    box(p, 3.191, 0.676, 0.059, 0.013, alloy, 0, 0.141, s * 0.901);
    box(p, 0.064, 0.676, 1.843, 0.013, alloy, s * 1.572, 0.141);
    for (let j = 0; j < 4; j++) {
      box(p, 3.187, 0.04, 0.082, 0.01, silver, 0, -0.113 + j * 0.175, 0.903 * s);
      box(p, 0.084, 0.04, 1.851, 0.011, silver, 1.572 * s, -0.113 + j * 0.175);
    }
    for (let x of [-1.561, 0, 1.561]) box(p, 0.092, 0.744, 0.097, 0.012, gray, x, 0.127, s * 0.929);
    wheel(p, -0.146, -0.403, s * 1.014, 0.423);
    box(p, 1.019, 0.063, 0.389, 0.022, ink, -0.146, 0.089, s * 1.059);
    for (let t of both) box(p, 0.46, 0.066, 0.379, 0.021, ink, -0.146 + 0.632 * t, -0.067, s * 1.059).rotation.z = -0.919 * t;
    rod(p, alloy, 0.087, 1.398, -0.264, s * 0.764, 3.01, -0.264, 0);
    box(p, 0.114, 0.17, 0.414, 0.027, red, -1.621, -0.25, s * 0.591);
    front(p, 0.065, 0.034, orange, 1.355, 0.13, 0.966 * s);
  }
  shaft(p, 0.103, 0.58, gray, 3.09, -0.262);
  box(p, 0.222, 0.131, 0.205, 0.048, alloy, 3.378, -0.29);
  cyl(p, 0.052, 0.538, gray, 2.836, -0.383);
  wheel(p, 2.836, -0.71, 0, 0.115);
}
function laser(p) {
  box(p, 1.936, 1.635, 1.381, 0.156, petrol);
  box(p, 1.976, 0.219, 1.466, 0.089, rubber, 0, -0.725);
  box(p, 1.977, 0.226, 1.465, 0.088, rubber, 0, 0.735);
  for (let s of both) {
    box(p, 0.17, 1.468, 1.463, 0.059, ink, s * 0.888, 0);
    cyl(p, 0.063, 0.074, alloy, 0.821 * s, -0.857, 0.51);
  }
  for (let i = 0; i < 3; i++) {
    let q = group(p, ...[[0.347, 0.826, 0], [0.291, 0.02, 0.69], [0.951, 0, -0.05]][i]);
    if (i === 1) q.rotation.x = half;
    if (i === 2) q.rotation.z = -half;
    box(q, 0.736, 0.126, 0.722, 0.05, rubber);
    box(q, 0.534, 0.383, 0.548, 0.055, glass, 0, 0.204);
    box(q, 0.563, 0.032, 0.563, 0.014, red, 0, 0.209);
    box(q, 0.643, 0.129, 0.668, 0.05, rubber, 0, 0.437);
    for (let s of both) for (let t of both) {
      cyl(q, 0.04, 0.441, ink, 0.273 * s, 0.226, 0.277 * t);
      cyl(q, 0.035, 0.016, alloy, 0.249 * s, 0.505, 0.245 * t);
    }
  }
  box(p, 0.251, 0.574, 0.073, 0.03, black, -0.504, 0.163, 0.691);
  box(p, 0.205, 0.218, 0.081, 0.034, red, -0.504, 0.23, 0.729);
  badge(p, "GLL 3-80", -0.413, -0.407, 0.735, 0.709);
}
const builders = [mower, drill, sander, saw, tower, ladder, washer, vacuum, generator, mixer, plate, heater, dryer, compressor, welder, tiller, hedge, blower, trailer, laser];
const defaults = [[-0.62, 0.35, 0], [0.51, 0.22, -0.12], [0.62, 0.39, -0.08], [-0.51, 0.41, 0.13], [-0.59, 0.23, 0], [-0.77, 0.19, 0], [-0.71, 0.19, 0], [-0.48, 0.24, 0], [-0.62, 0.251, 0], [-0.636, 0.27, 0], [-0.792, 0.29, 0], [0.774, 0.304, 0], [-0.68, 0.288, 0], [-0.634, 0.285, 0], [-0.719, 0.291, 0], [-0.711, 0.314, 0], [-0.701, 0.708, 0.125], [0.59, 0.334, -0.15], [-0.76, 0.49, 0], [-0.739, 0.427, 0.03]];
export function build(i) {
  const root = new T.Group(), model = group(root);
  builders[i](model);
  let bounds = new T.Box3().setFromObject(model, true);
  model.position.sub(bounds.getCenter(new T.Vector3()));
  let v = bounds.getSize(new T.Vector3());
  root.scale.setScalar(Math.min(4.25 / Math.max(v.y, v.x, v.z), 5.27 / v.length()));
  return root;
}
export function createScene(canvas, slot) {
  const renderer = new T.WebGLRenderer({ canvas, antialias: true, alpha: true, preserveDrawingBuffer: true, powerPreference: "low-power" });
  renderer.setClearColor(0, 0);
  const scene = new T.Scene(), eye = new T.OrthographicCamera(-3, 3, 3, -3, 0.1, 80);
  eye.position.z = 12;
  eye.lookAt(0, 0, 0);
  const pm = new T.PMREMGenerator(renderer), room = new RoomEnvironment();
  scene.environment = pm.fromScene(room, 0.05).texture;
  room.dispose();
  pm.dispose();
  scene.environmentIntensity = 0.83;
  const sun = (c, i, x, y, z) => add(scene, new T.DirectionalLight(c, i), x, y, z);
  sun(16775924, 2.1, -3, 6, 4);
  sun(13623551, 2.6, 4, 3, -5);
  sun(16777215, 1.35, -4, -1, -3);
  const models = [], root = group(scene);
  let active = -1, yaw = 0, tilt = 0;
  function change(index) {
    if (index === active) return;
    if (active >= 0) models[active].visible = false;
    if (!models[index]) {
      let m = build(index);
      root.add(m);
      models[index] = m;
    }
    active = index;
    models[index].visible = true;
    yaw = 0;
    tilt = 0;
  }
  function size(w, h) {
    const res = Math.min(2, Math.max(1.25, window.devicePixelRatio || 1), 1500 / Math.max(w, h));
    renderer.setSize(Math.round(w * res), Math.round(h * res), false);
    const d = Math.max(2.42, 2.6 * h / w);
    eye.top = d;
    eye.bottom = -d;
    eye.right = d * w / h;
    eye.left = -eye.right;
    eye.updateProjectionMatrix();
  }
  function paint(t, spin = 0, k = 1, burst = 0) {
    models[active].traverse((o) => {
      var _a;
      const vec = o.userData.spread;
      if (!vec) return;
      const pos = (_a = o.userData).home ?? (_a.home = o.position.clone());
      o.position.copy(pos);
      o.position.x += vec[0] * burst;
      o.position.y += vec[1] * burst;
      o.position.z += vec[2] * burst;
    });
    const pose = defaults[active];
    root.rotation.set(pose[1] + tilt + 0.031 * Math.sin(t * 0.85), pose[0] + yaw + spin + 0.093 * Math.sin(t * 0.63), pose[2] + 0.021 * Math.sin(t * 0.9), "ZXY");
    root.position.y = 0.056 * Math.sin(t * 1.17) + (active === 0 ? 0.025 : 0);
    root.scale.setScalar(k);
    renderer.render(scene, eye);
  }
  function drag(x, y) {
    yaw += x;
    tilt = T.MathUtils.clamp(tilt + y, -0.91, 0.91);
  }
  function fit() {
    size(slot.clientWidth, slot.clientHeight);
  }
  return { change, paint, drag, fit, size };
}
