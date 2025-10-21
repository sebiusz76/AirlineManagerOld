function loadModal(url, modalId) {
    $.get(url, function (data) {
        const $modal = $(modalId);
        $modal.html(data);

        // Jeśli modal już istnieje — usuń go
        const existingModal = bootstrap.Modal.getInstance($modal[0]);
        if (existingModal) {
            existingModal.dispose();
        }

        const modal = new bootstrap.Modal($modal[0]);
        modal.show();
    });
}


// Obsługa logowania
$(document).on('submit', '#loginForm', function (e) {
    e.preventDefault();
    const modalId = '#loginModal';

    $.post('/Account/Login', $(this).serialize(), function (response) {
        if (response.success) {
            location.reload();
        } else {
            const modalId = '#loginModal';
            const $modal = $(modalId);
            $modal.html(response);

            const existingModal = bootstrap.Modal.getInstance($modal[0]);
            if (existingModal) {
                existingModal.dispose();
            }

            const modal = new bootstrap.Modal($modal[0]);
            modal.show();
        }
    });
});

// Obsługa rejestracji
$(document).on('submit', '#registerForm', function (e) {
    e.preventDefault();
    const modalId = '#registerModal';    

    $.post('/Account/Register', $(this).serialize(), function (response) {
        if (response.success) {
            location.reload();
        } else {
            const modalId = '#registerModal';
            const $modal = $(modalId);
            $modal.html(response);

            const existingModal = bootstrap.Modal.getInstance($modal[0]);
            if (existingModal) {
                existingModal.dispose();
            }

            const modal = new bootstrap.Modal($modal[0]);
            modal.show();
        }
    });
});

