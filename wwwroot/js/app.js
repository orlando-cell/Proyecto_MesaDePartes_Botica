// =========================================================
// Farmacia R&R Rosi — Lógica del navegador
// Consume la API REST del backend C# y muestra resultados.
// =========================================================

let usuarioActual = null;

// =========================================================
// 1. SESIÓN
// =========================================================
async function verificarSesion() {
  try {
    const respuesta = await fetch('/api/sesion');
    const datos = await respuesta.json();
    if (datos.autenticado) {
      usuarioActual = datos;
      mostrarAplicacion();
    } else {
      mostrarLogin();
    }
  } catch {
    mostrarLogin();
  }
}

function mostrarLogin() {
  document.getElementById('pantalla-login').hidden = false;
  document.getElementById('aplicacion').hidden = true;
}

function mostrarAplicacion() {
  document.getElementById('pantalla-login').hidden = true;
  document.getElementById('aplicacion').hidden = false;
  document.getElementById('usuario-actual').textContent = usuarioActual.nombre;
  document.getElementById('rol-actual').textContent = usuarioActual.rol;
  aplicarPermisos();
  activarSeccion('seccion-listar');
  cargarListaFacturas();
  cargarCodigoSiguiente();
}

function aplicarPermisos() {
  const rol = usuarioActual.rol;
  document.querySelectorAll('.permiso-modificar').forEach(el => {
    el.hidden = (rol !== 'SuperAdministrador' && rol !== 'Administrador');
  });
  document.querySelectorAll('.permiso-eliminar').forEach(el => {
    el.hidden = (rol !== 'SuperAdministrador' && rol !== 'Administrador');
  });
  document.querySelectorAll('.permiso-auditoria').forEach(el => {
    el.hidden = (rol !== 'SuperAdministrador' && rol !== 'Administrador');
  });
  document.querySelectorAll('.permiso-usuarios').forEach(el => {
    el.hidden = (rol !== 'SuperAdministrador');
  });
}

async function cerrarSesion() {
  await fetch('/api/logout', { method: 'POST' });
  usuarioActual = null;
  mostrarLogin();
  document.getElementById('form-login').reset();
  document.getElementById('login-mensaje').textContent = '';
}

// Login
document.getElementById('form-login').addEventListener('submit', async (e) => {
  e.preventDefault();
  const campoUsuario = document.getElementById('login-usuario');
  const campoClave = document.getElementById('login-clave');
  const mensaje = document.getElementById('login-mensaje');

  const errorUsuario = validarUsuarioLogin(campoUsuario.value);
  const errorClave = validarClaveLogin(campoClave.value);
  aplicarEstadoLogin('login-usuario', 'error-login-usuario', errorUsuario);
  aplicarEstadoLogin('login-clave', 'error-login-clave', errorClave);
  if (errorUsuario || errorClave) {
    mensaje.textContent = 'Revisa los campos marcados en rojo.';
    mensaje.className = 'mt-3 small fw-semibold text-center text-danger';
    return;
  }

  mensaje.textContent = 'Verificando...';
  mensaje.className = 'mt-3 small fw-semibold text-center text-muted';
  try {
    const respuesta = await fetch('/api/login', {
      method: 'POST',
      headers: { 'Content-Type': 'application/json' },
      body: JSON.stringify({ Usuario: campoUsuario.value, Clave: campoClave.value })
    });
    const datos = await respuesta.json();
    if (respuesta.ok && datos.exito) {
      usuarioActual = { nombre: datos.nombre, rol: datos.rol, autenticado: true };
      mostrarAplicacion();
    } else {
      mensaje.textContent = datos.mensaje || 'Credenciales incorrectas.';
      mensaje.className = 'mt-3 small fw-semibold text-center text-danger';
    }
  } catch {
    mensaje.textContent = 'No se pudo conectar con el servidor.';
    mensaje.className = 'mt-3 small fw-semibold text-center text-danger';
  }
});

// =========================================================
// 2. NAVEGACIÓN ENTRE SECCIONES
// =========================================================
document.querySelectorAll('#menu-principal [data-seccion]').forEach(btn => {
  btn.addEventListener('click', () => {
    activarSeccion(btn.dataset.seccion);
  });
});

function activarSeccion(id) {
  document.querySelectorAll('.seccion').forEach(s => s.hidden = true);
  document.getElementById(id).hidden = false;
  document.querySelectorAll('#menu-principal .nav-link').forEach(b => b.classList.remove('active'));
  const boton = document.querySelector(`#menu-principal [data-seccion="${id}"]`);
  if (boton) boton.classList.add('active');
}

// =========================================================
// 3. UTILIDADES: mostrar mensajes y tablas
// =========================================================
function mostrarMensaje(elementoId, texto, tipo) {
  const el = document.getElementById(elementoId);
  el.textContent = texto;
  el.className = 'mt-3 fw-semibold mensaje-' + tipo;
}

function crearTablaFacturas(facturas) {
  if (!facturas || facturas.length === 0) {
    return '<p class="text-muted fst-small">Sin resultados.</p>';
  }
  let html = '<div class="table-responsive"><table class="tabla-facturas">';
  html += '<thead><tr>';
  html += '<th>Código</th><th>RUC</th><th>Proveedor</th><th>Fecha</th><th>Observación</th>';
  html += '</tr></thead><tbody>';
  for (const f of facturas) {
    html += '<tr>';
    html += `<td class="codigo-factura">${escapar(f.codigo)}</td>`;
    html += `<td>${escapar(f.ruc)}</td>`;
    html += `<td>${escapar(f.proveedor)}</td>`;
    html += `<td>${escapar(f.fecha)}</td>`;
    html += `<td>${escapar(f.observacion)}</td>`;
    html += '</tr>';
  }
  html += '</tbody></table></div>';
  html += `<p class="text-muted small mt-2">Total: ${facturas.length} registro(s)</p>`;
  return html;
}

function escapar(texto) {
  if (texto == null) return '';
  return String(texto)
    .replace(/&/g, '&amp;')
    .replace(/</g, '&lt;')
    .replace(/>/g, '&gt;')
    .replace(/"/g, '&quot;')
    .replace(/'/g, '&#039;');
}

// =========================================================
// 4. OJITO 👁 (mostrar / ocultar contraseña)
// =========================================================
function alternarClave(idInput, boton) {
  const input = document.getElementById(idInput);
  const icono = boton.querySelector('i');
  if (input.type === 'password') {
    input.type = 'text';
    icono.className = 'bi bi-eye-slash';
  } else {
    input.type = 'password';
    icono.className = 'bi bi-eye';
  }
}

// =========================================================
// 5. CONTADORES DE CARACTERES EN VIVO
// =========================================================
function agregarContador(inputId) {
  const input = document.getElementById(inputId);
  if (!input) return;
  const max = Number(input.getAttribute('maxlength')) || 0;
  if (max <= 0) return;
  const cont = document.createElement('div');
  cont.className = 'contador-caracteres';
  cont.textContent = `0 / ${max}`;
  input.insertAdjacentElement('afterend', cont);
  input.addEventListener('input', () => {
    const n = input.value.length;
    cont.textContent = `${n} / ${max}`;
    cont.classList.remove('cerca-limite', 'limite');
    if (n >= max) cont.classList.add('limite');
    else if (n >= max - 5) cont.classList.add('cerca-limite');
  });
}
['reg-ruc', 'reg-proveedor', 'reg-fecha', 'reg-observacion',
 'mod-codigo', 'mod-ruc', 'mod-proveedor', 'mod-fecha', 'mod-observacion',
 'nuevo-usuario', 'nueva-clave'].forEach(agregarContador);

// =========================================================
// 6. VALIDACIONES EN EL NAVEGADOR (respuesta inmediata)
// =========================================================
function validarRuc(valor) {
  const v = valor.trim();
  if (!/^[0-9]{11}$/.test(v)) return 'Debe tener exactamente 11 dígitos numéricos.';
  if (v.includes('00')) return 'No puede contener "00".';
  const prefijo = v.substring(0, 2);
  if (!['10','15','17','20'].includes(prefijo))
    return 'Debe empezar con 10, 15, 17 o 20.';
  return '';
}

function validarUsuarioLogin(valor) {
  if (valor.length < 3) return 'Mínimo 3 caracteres.';
  if (valor.length > 30) return 'Máximo 30 caracteres.';
  if (/\s/.test(valor)) return 'No puede contener espacios.';
  if (!/^[a-zA-Z0-9_.]+$/.test(valor)) return 'Solo letras, números, punto o guion bajo.';
  return '';
}

function validarProveedor(valor) {
  const v = valor.trim();
  if (v.length < 3) return 'Mínimo 3 caracteres.';
  if (v.length > 100) return 'Máximo 100 caracteres.';
  if (/[0-9]/.test(v)) return 'No puede contener números.';
  if (!/^[a-zA-ZáéíóúÁÉÍÓÚñÑ\s&.\-']+$/.test(v))
    return 'Solo letras, espacios, & . - \'';
  return '';
}

function validarClaveLogin(valor) {
  if (valor.length < 15) return 'Mínimo 15 caracteres.';
  if (valor.length > 60) return 'Máximo 60 caracteres.';
  if (/[\x00-\x1F\x7F-\x9F]/.test(valor)) return 'No se aceptan caracteres de control.';
  if (!/[a-zA-Z0-9]/.test(valor)) return 'Debe incluir al menos una letra o número.';
  return '';
}

// Como los campos de contraseña están dentro de input-group, el feedback
// se muestra a mano (Bootstrap no lo activa solo en ese caso).
function aplicarEstadoLogin(inputId, errorId, mensaje) {
  const input = document.getElementById(inputId);
  const caja = document.getElementById(errorId);
  if (mensaje) {
    input.classList.add('is-invalid');
    caja.textContent = mensaje;
    caja.style.display = 'block';
  } else {
    input.classList.remove('is-invalid');
    caja.textContent = '';
    caja.style.display = 'none';
  }
}

document.getElementById('login-usuario').addEventListener('input', (ev) => {
  aplicarEstadoLogin('login-usuario', 'error-login-usuario', validarUsuarioLogin(ev.target.value));
});
document.getElementById('login-clave').addEventListener('input', (ev) => {
  aplicarEstadoLogin('login-clave', 'error-login-clave', validarClaveLogin(ev.target.value));
});

function validarObservacion(valor) {
  const v = valor.trim();
  if (v.length === 0) return '';
  if (v.length < 5) return 'Mínimo 5 caracteres.';
  if (v.length > 60) return 'Máximo 60 caracteres.';
  if (/[0-9]/.test(v)) return 'No puede contener números.';
  const palabras = v.split(/\s+/).filter(Boolean);
  if (palabras.length < 2) return 'Mínimo 2 palabras.';
  if (!/^[a-zA-Z0-9áéíóúÁÉÍÓÚñÑ\s.,;:!?()\-']+$/.test(v))
    return 'Caracteres no permitidos.';
  return '';
}

function validarFecha(valor) {
  const v = valor.trim();
  if (v === '') return '';
  const hoy = new Date();
  const minimo = new Date(1999, 0, 1);
  let fecha;
  if (/^[0-9]{2}-[0-9]{2}-[0-9]{4}$/.test(v)) {
    const [d, m, a] = v.split('-').map(Number);
    fecha = new Date(a, m - 1, d);
    if (fecha.getDate() !== d || fecha.getMonth() !== m - 1 || fecha.getFullYear() !== a)
      return 'Fecha inexistente.';
  } else if (/^[0-9]{4}-[0-9]{2}-[0-9]{2}$/.test(v)) {
    const [a, m, d] = v.split('-').map(Number);
    fecha = new Date(a, m - 1, d);
    if (fecha.getDate() !== d || fecha.getMonth() !== m - 1 || fecha.getFullYear() !== a)
      return 'Fecha inexistente.';
  } else {
    return 'Formato: DD-MM-AAAA o AAAA-MM-DD.';
  }
  if (fecha < minimo) return 'No anterior a 1999.';
  if (fecha > hoy) return 'No puede ser futura.';
  return '';
}

function validarCodigo(valor) {
  const v = valor.trim().toUpperCase();
  if (!/^F[0-9]{3,}-[0-9]{4}$/.test(v)) return 'Formato: F001-9999';
  return '';
}

function aplicarEstado(inputId, errorId, mensaje) {
  const input = document.getElementById(inputId);
  const caja = document.getElementById(errorId);
  if (!input || !caja) return;
  if (mensaje) {
    input.classList.add('is-invalid');
    caja.textContent = mensaje;
  } else {
    input.classList.remove('is-invalid');
    caja.textContent = '';
  }
}

// Validación en vivo para el formulario de registro
['reg-ruc', 'reg-proveedor', 'reg-fecha', 'reg-observacion'].forEach(id => {
  const el = document.getElementById(id);
  if (!el) return;
  el.addEventListener('input', () => {
    if (id === 'reg-ruc') aplicarEstado(id, 'error-' + id, validarRuc(el.value));
    else if (id === 'reg-proveedor') aplicarEstado(id, 'error-' + id, validarProveedor(el.value));
    else if (id === 'reg-fecha') aplicarEstado(id, 'error-' + id, validarFecha(el.value));
    else if (id === 'reg-observacion') aplicarEstado(id, 'error-' + id, validarObservacion(el.value));
  });
});

// =========================================================
// 7. LISTAR FACTURAS
// =========================================================
async function cargarListaFacturas() {
  try {
    const respuesta = await fetch('/api/facturas');
    const datos = await respuesta.json();
    if (respuesta.ok) {
      facturasCache = datos.facturas || [];
      pintarFiltros();
      pintarTablaFiltrada();
    } else {
      document.getElementById('tabla-listar').innerHTML =
        `<p class="text-danger">${escapar(datos.error || 'Error al cargar')}</p>`;
    }
  } catch {
    document.getElementById('tabla-listar').innerHTML =
      '<p class="text-danger">No se pudo conectar con el servidor.</p>';
  }
}

async function cargarCodigoSiguiente() {
  try {
    const respuesta = await fetch('/api/facturas/siguiente-codigo');
    const datos = await respuesta.json();
    const el = document.getElementById('codigo-siguiente');
    if (el) el.textContent = datos.codigo || '—';
  } catch {}
}

// =========================================================
// 8. REGISTRAR
// =========================================================
document.getElementById('form-registrar').addEventListener('submit', async (e) => {
  e.preventDefault();
  const ruc = document.getElementById('reg-ruc').value;
  const proveedor = document.getElementById('reg-proveedor').value;
  const fecha = document.getElementById('reg-fecha').value;
  const observacion = document.getElementById('reg-observacion').value;

  const errores = [
    validarRuc(ruc), validarProveedor(proveedor),
    validarFecha(fecha), validarObservacion(observacion)
  ].filter(Boolean);

  if (errores.length > 0) {
    mostrarMensaje('resultado-registrar', 'Revisa los campos marcados en rojo.', 'error');
    return;
  }

  try {
    const respuesta = await fetch('/api/facturas', {
      method: 'POST',
      headers: { 'Content-Type': 'application/json' },
      body: JSON.stringify({ Ruc: ruc, Proveedor: proveedor, Fecha: fecha, Observacion: observacion })
    });
    const datos = await respuesta.json();
    if (respuesta.ok && datos.exito) {
      mostrarMensaje('resultado-registrar', datos.mensaje, 'exito');
      e.target.reset();
      cargarListaFacturas();
      cargarCodigoSiguiente();
    } else {
      mostrarMensaje('resultado-registrar', datos.mensaje || 'No se pudo registrar.', 'error');
    }
  } catch {
    mostrarMensaje('resultado-registrar', 'Error de conexión.', 'error');
  }
});

// =========================================================
// 9. BUSCAR
// =========================================================
document.getElementById('form-buscar-codigo').addEventListener('submit', async (e) => {
  e.preventDefault();
  const texto = document.getElementById('buscar-codigo-input').value.trim();
  const error = validarCodigo(texto);
  if (error) {
    document.getElementById('resultado-buscar-codigo').innerHTML =
      `<p class="text-danger small">Código con formato inválido. Ej: F001-9999</p>`;
    return;
  }
  const respuesta = await fetch(`/api/facturas/buscar?tipo=codigo&texto=${encodeURIComponent(texto)}`);
  const datos = await respuesta.json();
  document.getElementById('resultado-buscar-codigo').innerHTML =
    datos.total === 0
      ? `<p class="text-muted">No se encontró la factura ${escapar(texto.toUpperCase())}.</p>`
      : crearTablaFacturas(datos.facturas);
});

document.getElementById('form-buscar-proveedor').addEventListener('submit', async (e) => {
  e.preventDefault();
  const texto = document.getElementById('buscar-proveedor-input').value.trim();
  if (texto.length < 2) {
    document.getElementById('resultado-buscar-proveedor').innerHTML =
      `<p class="text-danger small">Escribe al menos 2 caracteres.</p>`;
    return;
  }
  const respuesta = await fetch(`/api/facturas/buscar?tipo=proveedor&texto=${encodeURIComponent(texto)}`);
  const datos = await respuesta.json();
  document.getElementById('resultado-buscar-proveedor').innerHTML =
    datos.total === 0
      ? `<p class="text-muted">Sin resultados para "${escapar(texto)}".</p>`
      : crearTablaFacturas(datos.facturas);
});

// =========================================================
// 10. ORDENAR
// =========================================================
async function ordenar(criterio) {
  const info = document.getElementById('info-ordenamiento');
  info.textContent = 'Ordenando...';
  const respuesta = await fetch(`/api/facturas/ordenar?criterio=${encodeURIComponent(criterio)}`);
  const datos = await respuesta.json();
  if (!respuesta.ok) {
    info.innerHTML = `<span class="text-danger">${escapar(datos.error)}</span>`;
    return;
  }
  info.innerHTML =
    `<strong>Método:</strong> ${escapar(datos.metodo)}<br>` +
    (datos.consultaSql ? `<strong>SQL:</strong> <code>${escapar(datos.consultaSql)}</code><br>` : '') +
    `<strong>Tiempo:</strong> ${datos.milisegundos.toFixed(2)} ms · <strong>Total:</strong> ${datos.total}`;
  document.getElementById('tabla-ordenar').innerHTML = crearTablaFacturas(datos.facturas);
}

// =========================================================
// 11. MODIFICAR
// =========================================================
['mod-ruc', 'mod-proveedor', 'mod-fecha', 'mod-observacion'].forEach(id => {
  const el = document.getElementById(id);
  if (!el) return;
  el.addEventListener('input', () => {
    if (id === 'mod-ruc') aplicarEstado(id, 'error-' + id, el.value ? validarRuc(el.value) : '');
    else if (id === 'mod-proveedor') aplicarEstado(id, 'error-' + id, el.value ? validarProveedor(el.value) : '');
    else if (id === 'mod-fecha') aplicarEstado(id, 'error-' + id, el.value ? validarFecha(el.value) : '');
    else if (id === 'mod-observacion') aplicarEstado(id, 'error-' + id, el.value ? validarObservacion(el.value) : '');
  });
});

document.getElementById('form-modificar').addEventListener('submit', async (e) => {
  e.preventDefault();
  const codigo = document.getElementById('mod-codigo').value.trim();
  const errorCodigo = validarCodigo(codigo);
  aplicarEstado('mod-codigo', 'error-mod-codigo', errorCodigo);
  if (errorCodigo) return;

  const ruc = document.getElementById('mod-ruc').value;
  const proveedor = document.getElementById('mod-proveedor').value;
  const fecha = document.getElementById('mod-fecha').value;
  const observacion = document.getElementById('mod-observacion').value;

  try {
    const respuesta = await fetch(`/api/facturas/${encodeURIComponent(codigo)}`, {
      method: 'PUT',
      headers: { 'Content-Type': 'application/json' },
      body: JSON.stringify({ Ruc: ruc, Proveedor: proveedor, Fecha: fecha, Observacion: observacion })
    });
    const datos = await respuesta.json();
    if (respuesta.ok && datos.exito) {
      mostrarMensaje('resultado-modificar', datos.mensaje, 'exito');
      cargarListaFacturas();
    } else {
      mostrarMensaje('resultado-modificar', datos.mensaje || 'No se pudo modificar.', 'error');
    }
  } catch {
    mostrarMensaje('resultado-modificar', 'Error de conexión.', 'error');
  }
});

// =========================================================
// 12. ELIMINAR
// =========================================================
document.getElementById('form-eliminar').addEventListener('submit', async (e) => {
  e.preventDefault();
  const codigo = document.getElementById('eliminar-codigo').value.trim();
  if (validarCodigo(codigo)) {
    document.getElementById('resultado-eliminar').innerHTML =
      '<p class="text-danger small">Código con formato inválido.</p>';
    return;
  }
  if (!confirm(`¿Eliminar definitivamente la factura ${codigo.toUpperCase()}?\n\nEsta acción no se puede deshacer.`)) {
    document.getElementById('resultado-eliminar').innerHTML =
      '<p class="text-muted">Eliminación cancelada.</p>';
    return;
  }
  const respuesta = await fetch(`/api/facturas/${encodeURIComponent(codigo)}`, { method: 'DELETE' });
  const datos = await respuesta.json();
  if (respuesta.ok && datos.exito) {
    document.getElementById('resultado-eliminar').innerHTML =
      `<p class="mensaje-exito fw-semibold">${escapar(datos.mensaje)}</p>`;
    e.target.reset();
    cargarListaFacturas();
  } else {
    document.getElementById('resultado-eliminar').innerHTML =
      `<p class="text-danger">${escapar(datos.mensaje || 'No se pudo eliminar.')}</p>`;
  }
});

// =========================================================
// 13. EXPORTAR
// =========================================================
document.getElementById('form-exportar').addEventListener('submit', async (e) => {
  e.preventDefault();
  const cantidad = document.getElementById('exportar-cantidad').value;
  const url = cantidad ? `/api/exportar?cantidad=${encodeURIComponent(cantidad)}` : '/api/exportar';
  try {
    const respuesta = await fetch(url);
    if (!respuesta.ok) {
      const datos = await respuesta.json();
      mostrarMensaje('resultado-exportar', datos.mensaje || 'No se pudo exportar.', 'error');
      return;
    }
    const blob = await respuesta.blob();
    const nombre = respuesta.headers.get('Content-Disposition')?.split('filename=')[1]?.replace(/"/g, '') || 'reporte.xlsx';
    const enlace = document.createElement('a');
    enlace.href = URL.createObjectURL(blob);
    enlace.download = nombre;
    enlace.click();
    URL.revokeObjectURL(enlace.href);
    mostrarMensaje('resultado-exportar', `Descargado: ${nombre}`, 'exito');
  } catch {
    mostrarMensaje('resultado-exportar', 'Error al generar el reporte.', 'error');
  }
});

// =========================================================
// 14. AUDITORÍA
// =========================================================
document.getElementById('form-auditoria').addEventListener('submit', async (e) => {
  e.preventDefault();
  const cantidad = document.getElementById('auditoria-cantidad').value || 30;
  const respuesta = await fetch(`/api/auditoria?cantidad=${encodeURIComponent(cantidad)}`);
  const datos = await respuesta.json();
  if (!respuesta.ok) {
    document.getElementById('tabla-auditoria').innerHTML =
      `<p class="text-danger">${escapar(datos.error || 'Acceso denegado')}</p>`;
    return;
  }
  if (!datos.eventos || datos.eventos.length === 0) {
    document.getElementById('tabla-auditoria').innerHTML =
      '<p class="text-muted">Sin eventos registrados.</p>';
    return;
  }
  let html = '<div class="table-responsive"><table class="tabla-facturas"><thead><tr>';
  html += '<th>Fecha y hora</th><th>Usuario</th><th>Acción</th><th>Detalle</th>';
  html += '</tr></thead><tbody>';
  for (const ev of datos.eventos) {
    html += '<tr>';
    html += `<td>${escapar(ev.fechaHora)}</td>`;
    html += `<td><strong>${escapar(ev.usuario)}</strong></td>`;
    html += `<td><span class="badge bg-secondary">${escapar(ev.accion)}</span></td>`;
    html += `<td>${escapar(ev.detalle)}</td>`;
    html += '</tr>';
  }
  html += `</tbody></table></div><p class="text-muted small mt-2">Mostrando ${datos.eventos.length} evento(s)</p>`;
  document.getElementById('tabla-auditoria').innerHTML = html;
});

// =========================================================
// 15. GESTIÓN DE USUARIOS (solo SuperAdministrador)
// =========================================================
async function cargarUsuarios() {
  const lista = document.getElementById('lista-usuarios');
  if (!lista) return;
  try {
    const respuesta = await fetch('/api/usuarios');
    const datos = await respuesta.json();
    if (!respuesta.ok) {
      lista.innerHTML = `<p class="text-danger">${escapar(datos.error || 'Acceso denegado')}</p>`;
      return;
    }
    if (!datos.usuarios || datos.usuarios.length === 0) {
      lista.innerHTML = '<p class="text-muted">Sin usuarios.</p>';
      return;
    }
    let html = '<div class="list-group">';
    for (const u of datos.usuarios) {
      const badgeColor = u.rol === 'SUPERADMINISTRADOR' ? 'warning text-dark'
                       : u.rol === 'ADMINISTRADOR' ? 'primary' : 'success';
      html += `<div class="list-group-item">
        <div class="d-flex justify-content-between align-items-center">
          <div>
            <strong>${escapar(u.nombreUsuario)}</strong>
            <span class="badge bg-${badgeColor} ms-2">${escapar(u.rol)}</span>
          </div>
                    <div class="btn-group btn-group-sm">
            <button class="btn btn-outline-primary" onclick="cambiarRol('${escapar(u.nombreUsuario)}')">Rol</button>
            <button class="btn btn-outline-warning" onclick="cambiarClave('${escapar(u.nombreUsuario)}')">Clave</button>
            <button class="btn btn-outline-danger" onclick="eliminarUsuario('${escapar(u.nombreUsuario)}')">Eliminar</button>
          </div>
        </div>
      </div>`;
    }
    html += '</div>';
    lista.innerHTML = html;
  } catch {
    lista.innerHTML = '<p class="text-danger">Error al cargar usuarios.</p>';
  }
}

async function cambiarRol(nombre) {
  const nuevo = prompt(`Nuevo rol para "${nombre}":\n(SuperAdministrador, Administrador, Registrador)`);
  if (!nuevo) return;
  const respuesta = await fetch(`/api/usuarios/${encodeURIComponent(nombre)}/rol`, {
    method: 'PUT',
    headers: { 'Content-Type': 'application/json' },
    body: JSON.stringify({ Rol: nuevo })
  });
  const datos = await respuesta.json();
  alert(datos.mensaje || datos.error);
  cargarUsuarios();
}

async function cambiarClave(nombre) {
  const nueva = prompt(`Nueva clave para "${nombre}" (mín. 8, con letras y números):`);
  if (!nueva) return;
  const respuesta = await fetch(`/api/usuarios/${encodeURIComponent(nombre)}/clave`, {
    method: 'PUT',
    headers: { 'Content-Type': 'application/json' },
    body: JSON.stringify({ Clave: nueva })
  });
  const datos = await respuesta.json();
  alert(datos.mensaje || datos.error);
}

async function eliminarUsuario(nombre) {
  if (!confirm(`¿Eliminar definitivamente al usuario "${nombre}"?\n\nEsta acción no se puede deshacer.`)) {
    return;
  }
  try {
    const respuesta = await fetch(`/api/usuarios/${encodeURIComponent(nombre)}`, { method: 'DELETE' });
    const datos = await respuesta.json();
    if (respuesta.ok && datos.exito) {
      alert(datos.mensaje);
    } else {
      alert(datos.mensaje || 'No se pudo eliminar el usuario.');
    }
    cargarUsuarios();
  } catch {
    alert('Error de conexión al eliminar el usuario.');
  }
}

document.getElementById('form-crear-usuario').addEventListener('submit', async (e) => {
  e.preventDefault();
  const nombre = document.getElementById('nuevo-usuario').value.trim();
  const clave = document.getElementById('nueva-clave').value;
  const rol = document.getElementById('nuevo-rol').value;

  let errores = [];
  if (nombre.length < 3 || nombre.length > 30 || !/^[a-zA-Z0-9_.]+$/.test(nombre))
    errores.push('Nombre: 3-30 caracteres, solo letras, números, punto o guion bajo.');
  if (clave.length < 15 || clave.length > 30 ||
      /[\x00-\x1F\x7F-\x9F]/.test(clave) || !/[a-zA-Z0-9]/.test(clave))
    errores.push('Clave: mínimo 15 caracteres, sin caracteres de control.');
  if (!rol) errores.push('Seleccione un rol.');

  if (errores.length) {
    mostrarMensaje('resultado-crear-usuario', errores.join(' '), 'error');
    return;
  }

  const respuesta = await fetch('/api/usuarios', {
    method: 'POST',
    headers: { 'Content-Type': 'application/json' },
    body: JSON.stringify({ Usuario: nombre, Clave: clave, Rol: rol })
  });
  const datos = await respuesta.json();
  if (respuesta.ok && datos.exito) {
    mostrarMensaje('resultado-crear-usuario', datos.mensaje, 'exito');
    e.target.reset();
    cargarUsuarios();
  } else {
    mostrarMensaje('resultado-crear-usuario', datos.mensaje || 'Error', 'error');
  }
});

// Recargar usuarios al entrar a la sección
document.querySelector('[data-seccion="seccion-usuarios"]').addEventListener('click', cargarUsuarios);
document.querySelector('[data-seccion="seccion-auditoria"]').addEventListener('click', () => {
  document.getElementById('form-auditoria').dispatchEvent(new Event('submit'));
});

// =========================================================
// 16. FILTRO POR AÑO Y MES — tarjetas visuales del listado
// Nivel 1: tarjetas por año ("Todos" + un tarjeta por año con datos).
// Nivel 2: al elegir un año aparecen SOLO los 12 meses de ese año
//          (con su conteo; los meses sin facturas salen apagados).
// Todo se calcula en el navegador sobre la caché de /api/facturas:
// no se hace ninguna consulta extra a la base de datos.
// =========================================================
let facturasCache = [];
let filtroAnio = null;   // null = todos los años; si no, 'AAAA'
let filtroMes = null;    // null = todo el año;   si no, 'AAAA-MM'

const NOMBRES_MES = ['Ene','Feb','Mar','Abr','May','Jun','Jul','Ago','Sep','Oct','Nov','Dic'];

function claveAnio(fecha) { return (fecha || '').substring(0, 4); }   // '2026-11-26' -> '2026'
function claveMes(fecha)  { return (fecha || '').substring(0, 7); }   // '2026-11-26' -> '2026-11'
function nombreMes(clave) {                                          // '2026-11' -> 'Nov 2026'
  const partes = clave.split('-');
  return NOMBRES_MES[Number(partes[1]) - 1] + ' ' + partes[0];
}

function pintarFiltros() {
  const contAnios = document.getElementById('tarjetas-anios');
  const contMeses = document.getElementById('tarjetas-meses');
  const tituloMeses = document.getElementById('titulo-meses');
  if (!contAnios || !contMeses) return;

  // ---- Conteos por año ----
  const porAnio = {};
  for (const f of facturasCache) {
    const a = claveAnio(f.fecha);
    porAnio[a] = (porAnio[a] || 0) + 1;
  }
  // Si el año filtrado ya no tiene facturas (se eliminaron), se limpia el filtro
  if (filtroAnio !== null && !porAnio[filtroAnio]) {
    filtroAnio = null;
    filtroMes = null;
  }

  const anios = Object.keys(porAnio).sort().reverse();   // año más reciente primero
  const total = facturasCache.length;
  const altura = (n, max) => 60 + Math.round((n / Math.max(max, 1)) * 100);

  // ---- NIVEL 1: tarjetas de años ----
  let htmlAnios = `<button type="button" data-anio="todos" style="height:${altura(total, total)}px"
      class="tarjeta-mes total ${filtroAnio === null ? 'activa' : ''}">
      <span class="num">${total}</span><span class="etq">Todos</span></button>`;
  for (const a of anios) {
    htmlAnios += `<button type="button" data-anio="${a}" style="height:${altura(porAnio[a], total)}px"
        class="tarjeta-mes ${filtroAnio === a ? 'activa' : ''}">
        <span class="num">${porAnio[a]}</span><span class="etq">${a}</span></button>`;
  }
  contAnios.innerHTML = htmlAnios;

  contAnios.querySelectorAll('.tarjeta-mes').forEach(boton => {
    boton.addEventListener('click', () => {
      const valor = boton.dataset.anio;
      filtroAnio = (valor === 'todos' || filtroAnio === valor) ? null : valor;
      filtroMes = null;                 // al cambiar de año se limpia el mes elegido
      pintarFiltros();
      pintarTablaFiltrada();
    });
  });

  // ---- NIVEL 2: los 12 meses del año elegido ----
  if (filtroAnio === null) {
    contMeses.hidden = true;
    contMeses.innerHTML = '';
    tituloMeses.hidden = true;
    return;
  }
  tituloMeses.hidden = false;
  tituloMeses.textContent = 'Meses de ' + filtroAnio + ':';
  contMeses.hidden = false;

  const porMes = {};
  for (const f of facturasCache) {
    if (claveAnio(f.fecha) === filtroAnio) {
      const m = claveMes(f.fecha);
      porMes[m] = (porMes[m] || 0) + 1;
    }
  }
  const totalAnio = porAnio[filtroAnio] || 1;

  let htmlMeses = '';
  for (let m = 1; m <= 12; m++) {
    const clave = filtroAnio + '-' + String(m).padStart(2, '0');
    const n = porMes[clave] || 0;
    const sinDatos = n === 0;
    htmlMeses += `<button type="button" data-mes="${clave}" ${sinDatos ? 'disabled' : ''}
        style="height:${sinDatos ? 55 : altura(n, totalAnio)}px"
        class="tarjeta-mes ${sinDatos ? 'deshabilitada' : ''} ${filtroMes === clave ? 'activa' : ''}">
        <span class="num">${n}</span><span class="etq">${NOMBRES_MES[m - 1]}</span></button>`;
  }
  contMeses.innerHTML = htmlMeses;

  contMeses.querySelectorAll('.tarjeta-mes:not([disabled])').forEach(boton => {
    boton.addEventListener('click', () => {
      const valor = boton.dataset.mes;
      filtroMes = (filtroMes === valor) ? null : valor;   // clic repetido quita el mes
      pintarFiltros();
      pintarTablaFiltrada();
    });
  });
}

function pintarTablaFiltrada() {
  const resumen = document.getElementById('resumen-meses');
  let visibles = facturasCache;
  const etiquetas = [];
  if (filtroAnio) {
    visibles = visibles.filter(f => claveAnio(f.fecha) === filtroAnio);
    etiquetas.push(filtroAnio);
  }
  if (filtroMes) {
    visibles = visibles.filter(f => claveMes(f.fecha) === filtroMes);
    etiquetas.push(nombreMes(filtroMes));
  }
  if (etiquetas.length === 0) {
    resumen.innerHTML =
      `Mostrando las <strong>${facturasCache.length}</strong> facturas registradas. ` +
      `Elige un año para ver sus 12 meses.`;
  } else {
    resumen.innerHTML =
      `<strong>${visibles.length}</strong> facturas coinciden con tu búsqueda, de ` +
      `<strong>${facturasCache.length}</strong> en total. ` +
      etiquetas.map(t => `<span class="badge bg-info text-white ms-1">${t}</span>`).join('');
  }
  document.getElementById('tabla-listar').innerHTML = crearTablaFacturas(visibles);
}

// =========================================================
// ARRANQUE
// =========================================================
verificarSesion();