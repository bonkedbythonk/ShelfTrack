(function () {
    var input = document.getElementById('q');
    var list = document.getElementById('suggestions');
    if (!input || !list) return;

    var form = input.closest('form');
    var timer = null;
    var controller = null;
    var items = [];
    var active = -1;

    function close() {
        list.hidden = true;
        list.innerHTML = '';
        items = [];
        active = -1;
        input.setAttribute('aria-expanded', 'false');
        input.removeAttribute('aria-activedescendant');
    }

    function highlight(index) {
        var options = list.querySelectorAll('[role=option]');
        options.forEach(function (option, i) {
            option.setAttribute('aria-selected', i === index ? 'true' : 'false');
        });
        active = index;
        if (index >= 0) input.setAttribute('aria-activedescendant', options[index].id);
        else input.removeAttribute('aria-activedescendant');
    }

    function choose(index) {
        input.value = items[index].title;
        close();
        form.submit();
    }

    function show(results) {
        list.innerHTML = '';
        items = results;
        if (!results.length) {
            close();
            return;
        }
        results.forEach(function (result, i) {
            var li = document.createElement('li');
            li.id = 'suggestion-' + i;
            li.setAttribute('role', 'option');
            li.setAttribute('aria-selected', 'false');
            var title = document.createElement('div');
            title.className = 'suggestion-title';
            title.textContent = result.title;
            var author = document.createElement('div');
            author.className = 'suggestion-author';
            author.textContent = result.author || '';
            li.appendChild(title);
            li.appendChild(author);
            li.addEventListener('mousedown', function (event) {
                event.preventDefault();
                choose(i);
            });
            list.appendChild(li);
        });
        list.hidden = false;
        input.setAttribute('aria-expanded', 'true');
        highlight(-1);
    }

    function search(text) {
        if (controller) controller.abort();
        controller = new AbortController();
        fetch('?handler=Suggest&q=' + encodeURIComponent(text), { signal: controller.signal, headers: { Accept: 'application/json' } })
            .then(function (response) {
                if (!response.ok) throw new Error('suggest failed');
                return response.json();
            })
            .then(function (results) {
                if (input.value.trim() === text) show(results);
            })
            .catch(function (error) {
                if (error.name !== 'AbortError') close();
            });
    }

    input.addEventListener('input', function () {
        clearTimeout(timer);
        var text = input.value.trim();
        if (text.length < 3) {
            if (controller) controller.abort();
            close();
            return;
        }
        timer = setTimeout(function () { search(text); }, 300);
    });

    input.addEventListener('keydown', function (event) {
        if (list.hidden) return;
        if (event.key === 'ArrowDown') {
            event.preventDefault();
            highlight((active + 1) % items.length);
        } else if (event.key === 'ArrowUp') {
            event.preventDefault();
            highlight(active <= 0 ? items.length - 1 : active - 1);
        } else if (event.key === 'Enter' && active >= 0) {
            event.preventDefault();
            choose(active);
        } else if (event.key === 'Escape') {
            close();
        }
    });

    input.addEventListener('blur', close);
})();
