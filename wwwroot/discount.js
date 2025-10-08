document.addEventListener("DOMContentLoaded", function() {
    document.getElementById('discount-row').addEventListener('click', function(e){
        if (e.target.classList.contains('discount')) {
            e.preventDefault();
            document.getElementById('code').innerText = e.target.dataset['code'];
            document.getElementById('product').innerText = e.target.dataset['product'];
            document.getElementById('percent').innerText = e.target.dataset['percent'];
            bootstrap.Toast.getOrCreateInstance(document.getElementById('liveToast')).show();
        }
    });
});