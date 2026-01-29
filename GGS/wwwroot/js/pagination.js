// JavaScript para paginación AJAX de categorías sin recargar la página
document.addEventListener('DOMContentLoaded', function() {
    
    // Scroll automático al cargar la página (para cuando se recarga)
    if (window.location.hash) {
        setTimeout(function() {
            const targetId = window.location.hash.substring(1);
            const targetElement = document.getElementById(targetId);
            if (targetElement) {
                targetElement.scrollIntoView({ behavior: 'smooth', block: 'start' });
            }
        }, 100);
    }
    
    // Interceptar clics en los links de paginación
    document.addEventListener('click', function(e) {
        // Manejar paginación de recientes (AJAX)
        const linkRecientes = e.target.closest('.pagination-recientes .pagination-link-recientes');
        if (linkRecientes) {
            e.preventDefault();
            
            const page = linkRecientes.dataset.page;
            const recientesSection = document.getElementById('videojuegos-recientes');
            
            if (!recientesSection) return;
            
            // Mostrar indicador de carga
            const gridContainer = recientesSection.querySelector('.grid-videojuegos-publico');
            if (gridContainer) {
                gridContainer.style.opacity = '0.5';
                gridContainer.style.pointerEvents = 'none';
            }
            
            // Hacer petición AJAX
            fetch(`/Home/CargarRecientes?page=${page}`)
                .then(response => {
                    console.log('Response status:', response.status);
                    if (!response.ok) {
                        return response.text().then(text => {
                            console.error('Error response:', text);
                            throw new Error(`Error ${response.status}: ${text.substring(0, 200)}`);
                        });
                    }
                    return response.text();
                })
                .then(html => {
                    console.log('HTML recibido:', html.substring(0, 200));
                    // Actualizar el grid de videojuegos
                    if (gridContainer) {
                        const tempDiv = document.createElement('div');
                        tempDiv.innerHTML = html;
                        const newGrid = tempDiv.querySelector('.grid-videojuegos-publico');
                        
                        if (newGrid) {
                            gridContainer.innerHTML = newGrid.innerHTML;
                            gridContainer.style.opacity = '1';
                            gridContainer.style.pointerEvents = 'auto';
                        }
                    }
                    
                    // Actualizar la paginación completa (reconstruir botones de navegación)
                    const nav = recientesSection.querySelector('.pagination-recientes');
                    if (nav) {
                        const paginationUl = nav.querySelector('.pagination');
                        const totalPaginas = parseInt(nav.dataset.totalPaginas);
                        const currentPage = parseInt(page);
                        
                        // Reconstruir la paginación completa
                        let paginationHTML = '';
                        
                        // Botón primera página
                        if (currentPage > 1) {
                            paginationHTML += `
                                <li class="page-item">
                                    <a class="page-link pagination-link-recientes" href="#videojuegos-recientes" data-page="1" aria-label="Primera">
                                        <span aria-hidden="true">&laquo;&laquo;</span>
                                    </a>
                                </li>`;
                        }
                        
                        // Botones de páginas numeradas
                        for (let i = 1; i <= totalPaginas; i++) {
                            const activeClass = i === currentPage ? 'active' : '';
                            paginationHTML += `
                                <li class="page-item ${activeClass}">
                                    <a class="page-link pagination-link-recientes" href="#videojuegos-recientes" data-page="${i}">${i}</a>
                                </li>`;
                        }
                        
                        // Botón última página
                        if (currentPage < totalPaginas) {
                            paginationHTML += `
                                <li class="page-item">
                                    <a class="page-link pagination-link-recientes" href="#videojuegos-recientes" data-page="${totalPaginas}" aria-label="Última">
                                        <span aria-hidden="true">&raquo;&raquo;</span>
                                    </a>
                                </li>`;
                        }
                        
                        paginationUl.innerHTML = paginationHTML;
                    }
                    
                    // Scroll suave a la sección
                    recientesSection.scrollIntoView({ behavior: 'smooth', block: 'start' });
                    
                    // Actualizar URL sin recargar la página
                    const url = new URL(window.location);
                    url.searchParams.set('pageRecientes', page);
                    url.hash = 'videojuegos-recientes';
                    window.history.pushState({}, '', url);
                })
                .catch(error => {
                    console.error('Error completo:', error);
                    console.error('Error message:', error.message);
                    // Si falla el AJAX, restaurar la UI
                    if (gridContainer) {
                        gridContainer.style.opacity = '1';
                        gridContainer.style.pointerEvents = 'auto';
                    }
                    alert('Error al cargar los videojuegos: ' + error.message);
                });
            return;
        }
        
        // Manejar paginación de categorías (AJAX)
        const link = e.target.closest('.pagination-categoria .pagination-link');
        if (link) {
            e.preventDefault();
            
            const categoriaId = link.dataset.categoria;
            const page = link.dataset.page;
            const categoriaSection = document.getElementById(`categoria-${categoriaId}`);
            
            if (!categoriaSection) return;
            
            // Mostrar indicador de carga
            const gridContainer = categoriaSection.querySelector('.grid-videojuegos-publico');
            if (gridContainer) {
                gridContainer.style.opacity = '0.5';
                gridContainer.style.pointerEvents = 'none';
            }
            
            // Hacer petición AJAX
            fetch(`/Home/CargarCategoria?categoriaId=${categoriaId}&page=${page}`)
                .then(response => {
                    if (!response.ok) throw new Error('Error al cargar la página');
                    return response.text();
                })
                .then(html => {
                    // Actualizar el grid de videojuegos
                    if (gridContainer) {
                        const tempDiv = document.createElement('div');
                        tempDiv.innerHTML = html;
                        const newGrid = tempDiv.querySelector('.grid-videojuegos-publico');
                        
                        if (newGrid) {
                            gridContainer.innerHTML = newGrid.innerHTML;
                            gridContainer.style.opacity = '1';
                            gridContainer.style.pointerEvents = 'auto';
                        }
                    }
                    
                    // Actualizar la paginación completa (reconstruir botones de navegación)
                    const nav = categoriaSection.querySelector('.pagination-categoria');
                    if (nav) {
                        const paginationUl = nav.querySelector('.pagination');
                        const totalPaginas = parseInt(nav.dataset.totalPaginas);
                        const currentPage = parseInt(page);
                        
                        // Reconstruir la paginación completa
                        let paginationHTML = '';
                        
                        // Botón primera página
                        if (currentPage > 1) {
                            paginationHTML += `
                                <li class="page-item">
                                    <a class="page-link pagination-link" href="#categoria-${categoriaId}" data-page="1" data-categoria="${categoriaId}" aria-label="Primera">
                                        <span aria-hidden="true">&laquo;&laquo;</span>
                                    </a>
                                </li>`;
                        }
                        
                        // Botones de páginas numeradas
                        for (let i = 1; i <= totalPaginas; i++) {
                            const activeClass = i === currentPage ? 'active' : '';
                            paginationHTML += `
                                <li class="page-item ${activeClass}">
                                    <a class="page-link pagination-link" href="#categoria-${categoriaId}" data-page="${i}" data-categoria="${categoriaId}">${i}</a>
                                </li>`;
                        }
                        
                        // Botón última página
                        if (currentPage < totalPaginas) {
                            paginationHTML += `
                                <li class="page-item">
                                    <a class="page-link pagination-link" href="#categoria-${categoriaId}" data-page="${totalPaginas}" data-categoria="${categoriaId}" aria-label="Última">
                                        <span aria-hidden="true">&raquo;&raquo;</span>
                                    </a>
                                </li>`;
                        }
                        
                        paginationUl.innerHTML = paginationHTML;
                        
                        // Actualizar el data attribute de página actual
                        nav.dataset.paginaActual = page;
                    }
                    
                    // Scroll suave a la sección
                    categoriaSection.scrollIntoView({ behavior: 'smooth', block: 'start' });
                    
                    // Actualizar URL sin recargar la página
                    const url = new URL(window.location);
                    url.hash = `categoria-${categoriaId}`;
                    window.history.pushState({}, '', url);
                })
                .catch(error => {
                    console.error('Error:', error);
                    // Si falla el AJAX, restaurar la UI
                    if (gridContainer) {
                        gridContainer.style.opacity = '1';
                        gridContainer.style.pointerEvents = 'auto';
                    }
                    alert('Error al cargar los videojuegos. Por favor, intenta de nuevo.');
                });
        }
    });
    
    // Manejar botón "Atrás" del navegador
    window.addEventListener('popstate', function() {
        // Recargar la página cuando se use el botón atrás
        window.location.reload();
    });
});
